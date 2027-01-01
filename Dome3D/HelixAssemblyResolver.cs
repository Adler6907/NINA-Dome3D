using System;
using System.Reflection;
using System.Runtime.Loader;

namespace NINA.Dome3D {
    internal static class HelixAssemblyResolver {
        private static readonly object Gate = new object();
        private static Assembly helix;
        private static int registrations;

        internal static void Register() {
            lock (Gate) {
                if (registrations == 0) {
                    var context = AssemblyLoadContext.GetLoadContext(typeof(HelixAssemblyResolver).Assembly);
                    helix = context.LoadFromAssemblyName(new AssemblyName("HelixToolkit.Wpf, Version=2.24.0.0, Culture=neutral, PublicKeyToken=52aa3500039caf0d"));
                    AppDomain.CurrentDomain.AssemblyResolve += Resolve;
                }
                registrations++;
            }
        }

        internal static void Unregister() {
            lock (Gate) {
                if (registrations > 0 && --registrations == 0) {
                    AppDomain.CurrentDomain.AssemblyResolve -= Resolve;
                    helix = null;
                }
            }
        }

        private static Assembly Resolve(object sender, ResolveEventArgs args) {
            var requested = new AssemblyName(args.Name);
            lock (Gate) {
                if (helix == null || !string.Equals(requested.Name, "HelixToolkit.Wpf", StringComparison.OrdinalIgnoreCase))
                    return null;
                var actual = helix.GetName();
                if (requested.Version != null && requested.Version != actual.Version)
                    return null;
                var token = requested.GetPublicKeyToken();
                if (token != null && token.Length > 0 && !Convert.ToHexString(token).Equals(Convert.ToHexString(actual.GetPublicKeyToken()), StringComparison.OrdinalIgnoreCase))
                    return null;
                var owner = args.RequestingAssembly;
                if (owner != null && AssemblyLoadContext.GetLoadContext(owner) != AssemblyLoadContext.GetLoadContext(typeof(HelixAssemblyResolver).Assembly)
                    && AssemblyLoadContext.GetLoadContext(owner) != AssemblyLoadContext.Default)
                    return null;
                return helix;
            }
        }
    }
}
