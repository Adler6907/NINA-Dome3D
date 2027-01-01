using HelixToolkit.Wpf;
using NINA.Astrometry;
using NINA.Core.Utility;
using NINA.Equipment.Equipment.MyTelescope;
using NINA.Equipment.Interfaces.Mediator;
using NINA.Equipment.Interfaces.ViewModel;
using NINA.Dome3D.Util;
using NINA.Dome3D.Helpers;
using NINA.Profile;
using NINA.Profile.Interfaces;
using NINA.WPF.Base.ViewModel;
using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Model3D = NINA.Dome3D.Classes.Model3D;


namespace NINA.Dome3D.TelescopeModel {

    [Export(typeof(IDockableVM))]
    public partial class DomeModelVM : DockableVM, ITelescopeConsumer {
        private readonly ITelescopeMediator _telescopeMediator;
        private readonly IProfileService _profileService;
        private readonly IPluginOptionsAccessor _pluginOptions;

        private bool? _isSouthernHem = null;

        private IProfile _activeProfile;
        private static DateTime _lastDebugLog = DateTime.Now;

        [ImportingConstructor]
        public DomeModelVM(ITelescopeMediator telescopeMediator, IProfileService profileService, IDomeMediator domeMediator, ICameraMediator cameraMediator) : base(profileService) {
            _telescopeMediator = telescopeMediator;
            _profileService = profileService;
            _cameraMediator = cameraMediator;
            Title = "Dome3D";
            ImageGeometry = global::NINA.Dome3D.DomeBranding.CreateToolbarIcon();

            _pluginOptions = new PluginOptionsAccessor(profileService, Dome3DPlugin.PluginGuid);
            _profileService.ProfileChanged += ProfileService_ProfileChanged;
            _activeProfile = _profileService.ActiveProfile;

            if (_activeProfile != null) {
                _activeProfile.PluginSettings.PropertyChanged += ActiveProfile_PropertyChanged;
                if (_activeProfile.AstrometrySettings is System.ComponentModel.INotifyPropertyChanged site) site.PropertyChanged += SiteChanged;
            }

            LoadModel(true);
            LoadView();
            _telescopeMediator.RegisterConsumer(this);
            InitializeDome(domeMediator);
        }

        private void SiteChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e) {
            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == "Latitude") LoadModel();
        }

        private void ActiveProfile_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e) {
            // The slider can send many changes per second. Neither of these
            // visual preferences requires a fresh dome poll or an equipment build.
            if (DomePreviewOptions.IsRelevantProperty(e.PropertyName)) {
                if (e.PropertyName?.EndsWith(DomePreviewOptions.DomeFrontFade, StringComparison.Ordinal)==true ||
                    e.PropertyName?.EndsWith(DomePreviewOptions.DomeShowTelescopeSwitch, StringComparison.Ordinal)==true) {
                    RefreshViewOptions();
                    return;
                }
                RefreshDomeFromMediator();
            }
            LoadModel();
        }

        private void ProfileService_ProfileChanged(object sender, EventArgs e) 
        {
            if (_activeProfile != null) {
                _activeProfile.PluginSettings.PropertyChanged -= ActiveProfile_PropertyChanged;
                if (_activeProfile.AstrometrySettings is System.ComponentModel.INotifyPropertyChanged site) site.PropertyChanged -= SiteChanged;
            }
            _activeProfile = _profileService.ActiveProfile;
            if (_activeProfile != null) {
                _activeProfile.PluginSettings.PropertyChanged += ActiveProfile_PropertyChanged;
                if (_activeProfile.AstrometrySettings is System.ComponentModel.INotifyPropertyChanged site) site.PropertyChanged += SiteChanged;
            }
            LoadView();
            LoadModel();
        }

        private double _xAxisOffset = 0;
        public double XAxisOffset { 
            get { 
                return _xAxisOffset;
            } 
            set {
                if (_xAxisOffset != value) {
                    _xAxisOffset = value;
                    RaisePropertyChanged();
                }
            }
        }

        private double _yAxisOffset = 0;
        public double YAxisOffset {
            get {
                return _yAxisOffset;
            }
            set {
                if (_yAxisOffset != value) {
                    _yAxisOffset = value;
                    RaisePropertyChanged();
                }
            }
        }

        private double _zAxisOffset = 0;
        public double ZAxisOffset {
            get {
                return _zAxisOffset;
            }
            set {
                if (_zAxisOffset != value) {
                    _zAxisOffset = value;
                    RaisePropertyChanged();
                }
            }
        }

        private double _xAxis = 0;
        public double XAxis {
            get {
                return _xAxis;
            }
            set {
                if (_xAxis != value) {
                    _xAxis = value;
                    RaisePropertyChanged();
                }
            }
        }

        private double _yAxis = 0;
        public double YAxis {
            get {
                return _yAxis;
            }
            set {
                if (_yAxis != value) {
                    _yAxis = value;
                    RaisePropertyChanged();
                }
            }
        }

        private double _zAxis = 0;
        public double ZAxis {
            get {
                return _zAxis;
            }
            set {
                if (_zAxis != value) {
                    _zAxis = value;
                    RaisePropertyChanged();
                }
            }
        }

        public bool ModelOn { get; private set; } = false;
        public Material Compass { get; private set; }
        public bool CameraVis { get; private set; } = false;
        public System.Windows.Media.Media3D.Model3D Model { get; private set; }

        private Vector3D _upDirection;
        public Vector3D UpDirection {
            get {
                return _upDirection;
            }
            set {
                _upDirection = value;
                _pluginOptions.SetValueString(PluginOptions.UpDirection, value.ToString());
                RaisePropertyChanged(nameof(UpDirection));
            }
        }

        private Vector3D _lookDirection;
        public Vector3D LookDirection {
            get {
                return _lookDirection;
            }
            set {
                _lookDirection = value;
                _pluginOptions.SetValueString(PluginOptions.LookDirection, value.ToString());
                RaisePropertyChanged(nameof(LookDirection));
            }
        }

        private System.Windows.Media.Media3D.Point3D _position;
        public System.Windows.Media.Media3D.Point3D Position
            {
            get { return _position; }
            set {
                _position = value;
                _domeScene?.ViewFrom(value);
                _pluginOptions.SetValueString(PluginOptions.Position, value.ToString());
                RaisePropertyChanged(nameof(Position));
            }
            }

        public void Dispose() {
            DisposeDome();
            _telescopeMediator.RemoveConsumer(this);
            _profileService.ProfileChanged -= ProfileService_ProfileChanged;
            if (_activeProfile != null) {
                _activeProfile.PluginSettings.PropertyChanged -= ActiveProfile_PropertyChanged;
                if (_activeProfile.AstrometrySettings is System.ComponentModel.INotifyPropertyChanged site) site.PropertyChanged -= SiteChanged;
            }
        }

        public void UpdateDeviceInfo(TelescopeInfo deviceInfo) {
            if (!ModelOn) {
                ModelOn = true;
                RaisePropertyChanged(nameof(ModelOn));
            }

            var ra = deviceInfo.RightAscension;
            var dec = deviceInfo.Declination;
            var alignMode = deviceInfo.AlignmentMode;
            var southernHem = deviceInfo.SiteLatitude < 0;
            var latitude = deviceInfo.SiteLatitude;
            var siderealTime = deviceInfo.SiderealTime;
            var sideOfPier = deviceInfo.SideOfPier;

            Logger.Trace($"RA={ra} DEC={dec} Lat={latitude}");

            XAxisOffset = _pluginOptions.GetValueDouble(PluginOptions.XOffset, 0);
            YAxisOffset = _pluginOptions.GetValueDouble(PluginOptions.YOffset, 0);
            ZAxisOffset = _pluginOptions.GetValueDouble(PluginOptions.ZOffset, 0);

            bool valid = MountPose.HasCoordinates(ra, dec, siderealTime, latitude);
            var pos = valid
                ? Helpers.Position.TelescopeInfoToXYZ(deviceInfo, _profileService.ActiveProfile.MeridianFlipSettings.UseSideOfPier)
                : new Vector3D(double.NaN, double.NaN, double.NaN);

            var xPos = pos.X;
            var yPos = pos.Y;
            var zPos = pos.Z;

            if (double.IsFinite(xPos + XAxisOffset)) XAxis = xPos + XAxisOffset;
            if (double.IsFinite(yPos + YAxisOffset)) YAxis = yPos + YAxisOffset;
            if (deviceInfo.Connected && double.IsFinite(zPos + ZAxisOffset)) ZAxis = zPos + ZAxisOffset;
            // The 3D model can retain its last pose, but its percentages would be stale.
            _hasTelescopePosition = deviceInfo.Connected && valid &&
                double.IsFinite(xPos + XAxisOffset) && double.IsFinite(yPos + YAxisOffset) &&
                double.IsFinite(zPos + ZAxisOffset);
            LoadModel(southern: southernHem);

            var msg = "Device position: ";
            msg += $"Latitude={AstroUtil.DegreesToDMS(latitude)}, ";
            msg += $"Longitude={AstroUtil.DegreesToDMS(deviceInfo.SiteLongitude)}, ";
            msg += $"Altitude={AstroUtil.DegreesToDMS(deviceInfo.Altitude)}, ";
            msg += $"Azimuth = {AstroUtil.DegreesToDMS(deviceInfo.Azimuth)}, ";
            msg += $"Declination = {AstroUtil.DegreesToDMS(dec)}, ";
            msg += $"RightAscension = {AstroUtil.HoursToHMS(ra)}, ";
            msg += $"DegX = {Math.Round(XAxis, 2)}°, ";
            msg += $"DegY = {Math.Round(YAxis, 2)}°, ";
            msg += $"DegZ = {Math.Round(ZAxis, 2)}°, ";
            msg += $"SiderealTime = {AstroUtil.HoursToHMS(siderealTime)}, ";
            msg += $"SideOfPier = {sideOfPier}, ";
            msg += $"UseSideOfPier = {_profileService.ActiveProfile.MeridianFlipSettings.UseSideOfPier}, ";
            msg += $"Southern Hem = {southernHem}";

            if (DateTime.Now - _lastDebugLog >= TimeSpan.FromMinutes(5)) {
                _lastDebugLog = DateTime.Now;
                Logger.Debug(msg);
            } else {
                Logger.Trace(msg);
            }
        }

        private void LoadView() {

            var lookDirection = _pluginOptions.GetValueString(PluginOptions.LookDirection, null);
            try {
                LookDirection = Vector3D.Parse(lookDirection);
            }
            catch 
            {
                Logger.Info($"{nameof(PluginOptions.LookDirection)}={lookDirection} : not parseable, loading default");
                LookDirection = new Vector3D(43, 2480, -785);
            }

            var upDirection = _pluginOptions.GetValueString(PluginOptions.UpDirection, null);
            try { 
                UpDirection = Vector3D.Parse(upDirection);
            }
            catch {
                Logger.Info($"{nameof(PluginOptions.UpDirection)}={upDirection} : not parseable, loading default");
                UpDirection = new Vector3D(0, 0.5, 0.85);
            }

            var postion = _pluginOptions.GetValueString(PluginOptions.Position, null);
            try {
                Position = System.Windows.Media.Media3D.Point3D.Parse(postion);
            }
            catch {
                Logger.Info($"{nameof(PluginOptions.Position)}={postion} : not parseable, loading default");
                Position = new System.Windows.Media.Media3D.Point3D(-135, -2600, 1790);
            }
        }

        private void LoadModel(bool force = false, bool? southern = null) {
            var dispatcher=Application.Current?.Dispatcher;
            if (_domeDisposed || dispatcher==null || dispatcher.HasShutdownStarted) return;
            dispatcher.BeginInvoke(new Action(() => {
                if (_domeDisposed || dispatcher.HasShutdownStarted) return;
                // The polling thread passes a value only. Read and update the
                // hemisphere cache alongside the WPF material on the UI thread.
                if (southern.HasValue && _isSouthernHem != southern) {
                    try {
                        Compass = MaterialHelper.CreateImageMaterial(Model3D.GetCompassFile(southern.Value), 100);
                        _isSouthernHem = southern;
                        RaisePropertyChanged(nameof(Compass));
                        RaisePropertyChanged(nameof(DomeGroundCompass));
                    } catch (Exception ex) { Logger.Error(ex); }
                }
                try { UpdateEquipment(force); UpdateViews(); }
                catch (Exception ex) { Logger.Error(ex); }
            }));
        }
    }
}
