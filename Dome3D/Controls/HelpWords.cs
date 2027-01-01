// Extra measurement and operation notes. Existing optics, pier, roof and
// orientation instructions are shared with the settings page and manual.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NINA.Dome3D.Controls {
    internal static partial class HelpTopics {
        private enum Note {
            Design,
            Length,
            Diameter,
            Camera,
            Height,
            Width,
            Base,
            Wall,
            Slit,
            End,
            Outside,
            Away,
            Overhang,
            Thickness,
            Track,
            Posts,
            Simulation,
            Reset,
            Fade,
            Ticks,
            Letters,
            Status,
            Color,
            Hue,
            Saturation,
            Value,
            Auto,
            Rise,
            RoofWall,
            Side,
            Slope,
            Beam,
            Compass,
            Opening,
            Train,
            Turn,
            Reverse,
            Polar,
            Arm,
            Section
        }

        private static readonly Dictionary<string,string[]> words = new(StringComparer.OrdinalIgnoreCase) {
            ["en"] = new[] {
                "Choose the optical design to change the 3D tube model.", // Design
                "Measure from the back to the front of the tube, excluding the imaging train.", // Length
                "Use the outside diameter of the tube. Enter the clear aperture separately.", // Diameter
                "Measure across the widest part of the camera housing.", // Camera
                "Measure from the floor to the top of the mounting plate. For a bent pier, measure to the bend.", // Height
                "For a round pier, enter the diameter. Otherwise use the width across the flats.", // Width
                "At 0 the model calculates the base width.", // Base
                "Measure from the floor to the dome rotation ring.", // Wall
                "Measure the clear distance between the two edges of the slit.", // Slit
                "0° ends at the zenith. Negative values stop short of it, positive values extend past it.", // End
                "Use the outside dimensions of the fixed walls.", // Outside
                "Measure from the centre of the building. A negative value reverses the indicated direction.", // Away
                "How far the roof projects beyond the wall. The rear overhang reduces the clear opening.", // Overhang
                "Thickness of the roof panel, excluding its supports.", // Thickness
                "At 0 the rails extend by the full roof travel.", // Track
                "One pair supports both rails. Set 0 to hide the posts.", // Posts
                "Changes only the simulation in this window. No device moves.", // Simulation
                "Fit the complete model in the window again. Your settings stay unchanged.", // Reset
                "Cut away the near side in both 3D views. At 0% the enclosure is complete. The cut follows the camera.", // Fade
                "Short marks indicate 15°, longer ones 45° and the longest 90°.", // Ticks
                "The letters fade with the wall and shrink to fit the available space.", // Letters
                "Hide the top line to leave more room for the model.", // Status
                "Select a preset, enter a colour code or click the swatch.", // Color
                "Hue", // Hue
                "Saturation", // Saturation
                "Brightness", // Value
                "Automatic", // Auto
                "Measure from the mounting plate to the intersection of the RA and DEC axes.", // Rise
                "Floor to the top of the fixed wall.", // RoofWall
                "Height of the vertical section that moves with the roof.", // Side
                "Angle of the roof surface above horizontal. A flat roof stays level.", // Slope
                "Sets the cross-section of rails and posts.", // Beam
                "Shows north on the floor independently of wall labels.", // Compass
                "Clear opening equals travel minus overhang, limited to the building length.", // Opening
                "Measure from the tube end to the back of the camera.", // Train
                "Rotates the ridge or slope by 90°. The roof still travels in the same direction.", // Turn
                "Swaps the high and low edges of a single-slope roof.", // Reverse
                "Automatic mode uses the absolute site latitude. Turn it off to enter the polar altitude manually.", // Polar
                "Measure from the bend to the mounting flange along the polar axis.", // Arm
                "Expand or collapse this section. The current profile remembers the sections and scroll position for this session.", // Section
            },
            ["de"] = new[] {
                "Wähle die optische Bauart, die der Form deines Teleskops entspricht. Sie bestimmt das 3D-Modell.", // Design
                "Miss den Tubus vom hinteren bis zum vorderen Ende. Der Kamerastrang zählt separat.", // Length
                "Miss den Außendurchmesser des Tubus. Die freie optische Öffnung gibst du separat ein.", // Diameter
                "Miss den Durchmesser an der breitesten Stelle des Kameragehäuses.", // Camera
                "Miss vom Boden bis zur Oberkante der Montageplatte. Bei einer Knicksäule misst du entlang der unteren Säule bis zum Knick.", // Height
                "Bei einer runden Säule gilt der Durchmesser, bei einer achteckigen die Breite zwischen gegenüberliegenden Flächen.", // Width
                "Bei 0 berechnet Dome3D die Fußbreite aus den Säulenmaßen.", // Base
                "Miss senkrecht vom Boden bis zum Drehkranz der Kuppel.", // Wall
                "Miss die freie Breite zwischen den beiden Spaltkanten bei geöffnetem Verschluss.", // Slit
                "Bei 0° endet der Spalt im Zenit. −20° bedeutet 20° davor, +20° bedeutet 20° dahinter.", // End
                "Miss die festen Wände von Außenkante zu Außenkante.", // Outside
                "Miss ab der Gebäudemitte. Ein negativer Wert verschiebt die Säule entgegen der angegebenen Richtung.", // Away
                "Gib an, wie weit das Dach über die Wand hinausragt. Der hintere Überstand verkleinert die freie Öffnung.", // Overhang
                "Miss die Dicke der Dachfläche ohne die darunterliegenden Träger.", // Thickness
                "Bei 0 entspricht die Auslegerlänge dem maximalen Verfahrweg des Dachs.", // Track
                "Je ein Stützenpaar trägt beide Schienen. Bei 0 entfallen die Stützen.", // Posts
                "Ändert nur die Simulation in diesem Fenster. Die Geräte bleiben unverändert.", // Simulation
                "Passt das ganze Modell wieder ins Fenster ein. Deine Einstellungen bleiben erhalten.", // Reset
                "Blendet die dir zugewandte Seite in beiden 3D-Ansichten aus. Bei 0 % siehst du die ganze Sternwarte. Der Schnitt folgt deinem Blickwinkel.", // Fade
                "Kurze Striche markieren 15°, mittlere 45° und lange 90°.", // Ticks
                "Mit der Wand verblasst auch die Beschriftung. Zu große Buchstaben werden automatisch verkleinert.", // Letters
                "Blende die obere Zeile aus, um mehr Platz für das Modell zu schaffen.", // Status
                "Wähle eine Vorgabe, gib einen Farbcode ein oder klicke auf das Farbfeld.", // Color
                "Farbton", // Hue
                "Sättigung", // Saturation
                "Helligkeit", // Value
                "Automatisch", // Auto
                "Miss von der Montageplatte bis zum Schnittpunkt von Rektaszensions- und Deklinationsachse.", // Rise
                "Miss vom Boden bis zur Oberkante der festen Wand.", // RoofWall
                "Miss die Höhe des senkrechten Seitenteils, das sich mit dem Dach bewegt.", // Side
                "Neigung der Dachfläche gegenüber der Waagerechten. Das Flachdach bleibt eben.", // Slope
                "Bestimmt den Querschnitt der Träger und Stützen.", // Beam
                "Zeigt die Nordrichtung am Boden unabhängig von der Wandbeschriftung.", // Compass
                "Die freie Öffnung entspricht dem Verfahrweg abzüglich Überstand und ist auf die Gebäudelänge begrenzt.", // Opening
                "Miss vom Tubusende bis zur Rückseite der Kamera, einschließlich Auszug, Filterrad und Adaptern.", // Train
                "Dreht den First oder die Dachneigung um 90°. Die Rollrichtung bleibt gleich.", // Turn
                "Tauscht beim Pultdach die hohe und die niedrige Seite.", // Reverse
                "Die Automatik verwendet den Betrag des Standortbreitengrads. Schalte sie für eine manuelle Polhöhe aus.", // Polar
                "Miss vom Knick entlang der Polachse bis zum Anschlussflansch der Montierung.", // Arm
                "Klicke zum Auf- oder Zuklappen. Dome3D merkt sich die Rubriken und die Scrollposition für dieses Profil bis zum Ende der Sitzung.", // Section
            },
            ["fr"] = new[] {
                "Le type d’optique détermine le modèle 3D du tube.", // Design
                "Mesurez la longueur du tube sans le train d’imagerie.", // Length
                "Mesurez le diamètre extérieur du tube. L’ouverture optique se règle séparément.", // Diameter
                "Mesurez le boîtier de la caméra à son point le plus large.", // Camera
                "Mesurez du sol au dessus de la platine ou jusqu’au coude du pilier coudé.", // Height
                "Pour un pilier rond, indiquez le diamètre. Sinon, mesurez entre deux faces opposées.", // Width
                "À 0, la largeur du pied est calculée automatiquement.", // Base
                "Mesurez du sol au rail circulaire du dôme.", // Wall
                "Mesurez la largeur libre entre les bords de la fente.", // Slit
                "0° correspond au zénith. Une valeur négative arrête la fente avant, une valeur positive la prolonge au-delà.", // End
                "Mesurez les murs fixes de bord extérieur à bord extérieur.", // Outside
                "Mesurez depuis le centre du bâtiment. Une valeur négative inverse le sens indiqué.", // Away
                "Avancée du toit au-delà du mur. Le débord arrière réduit l’ouverture libre.", // Overhang
                "Épaisseur de la couverture sans les poutres.", // Thickness
                "À 0, la longueur suit la course maximale du toit.", // Track
                "Une paire soutient les deux rails. 0 masque les poteaux.", // Posts
                "Seule la simulation de cette fenêtre change. Aucun appareil ne bouge.", // Simulation
                "Recadre le modèle entier en conservant vos réglages.", // Reset
                "Masque la partie proche dans les deux vues 3D. À 0 %, tout est visible. La coupe suit la caméra.", // Fade
                "Les traits courts marquent 15°, les moyens 45° et les longs 90°.", // Ticks
                "Les lettres s’estompent avec le mur et rétrécissent si nécessaire.", // Letters
                "Masquez la ligne du haut pour agrandir la vue.", // Status
                "Choisissez une couleur, saisissez son code ou cliquez sur l’échantillon.", // Color
                "Teinte", // Hue
                "Saturation", // Saturation
                "Luminosité", // Value
                "Automatique", // Auto
                "Mesurez de la platine au croisement des axes AD et DEC.", // Rise
                "Du sol au sommet du mur fixe.", // RoofWall
                "Hauteur de la partie verticale qui suit le toit.", // Side
                "Inclinaison du toit sur l’horizontale. Un toit plat reste horizontal.", // Slope
                "Règle la section des poutres et poteaux.", // Beam
                "Indique le nord au sol indépendamment des lettres du mur.", // Compass
                "Ouverture libre égale à la course moins le débord, limitée à la longueur du bâtiment.", // Opening
                "Mesurez du bout du tube au dos de la caméra.", // Train
                "Tourne le faîtage ou la pente de 90° sans changer le sens de déplacement.", // Turn
                "Inverse les côtés haut et bas du toit à un pan.", // Reverse
                "Le mode automatique utilise la valeur absolue de la latitude du site. Désactivez-le pour saisir la hauteur du pôle.", // Polar
                "Mesurez du coude à la bride de la monture le long de l’axe polaire.", // Arm
                "Cliquez pour ouvrir ou fermer cette rubrique. Le profil conserve les rubriques et la position de défilement pendant la session.", // Section
            },
            ["it"] = new[] {
                "Lo schema ottico determina il modello 3D del tubo.", // Design
                "Misura il tubo senza il treno di ripresa.", // Length
                "Misura il diametro esterno del tubo. L’apertura ottica si imposta a parte.", // Diameter
                "Misura il corpo della camera nel punto più largo.", // Camera
                "Misura dal pavimento alla sommità della piastra o fino al gomito della colonna piegata.", // Height
                "Per una colonna tonda indica il diametro, altrimenti misura tra facce opposte.", // Width
                "Con 0 la larghezza della base è calcolata automaticamente.", // Base
                "Misura dal pavimento all’anello di rotazione della cupola.", // Wall
                "Misura la luce libera tra i bordi della fenditura.", // Slit
                "0° indica lo zenit. I valori negativi si fermano prima, quelli positivi vanno oltre.", // End
                "Misura i muri fissi da un bordo esterno all’altro.", // Outside
                "Misura dal centro dell’edificio. Un valore negativo inverte il verso indicato.", // Away
                "Sporgenza del tetto oltre la parete. Quella posteriore riduce l’apertura libera.", // Overhang
                "Spessore della copertura senza le travi.", // Thickness
                "Con 0 la lunghezza segue la corsa massima del tetto.", // Track
                "Una coppia sostiene entrambe le rotaie. 0 nasconde i sostegni.", // Posts
                "Cambia solo la simulazione in questa finestra. I dispositivi restano fermi.", // Simulation
                "Inquadra tutto il modello senza cambiare le impostazioni.", // Reset
                "Nasconde la parte vicina in entrambe le viste 3D. A 0% si vede tutto. La sezione segue la vista.", // Fade
                "Tratti corti a 15°, medi a 45° e lunghi a 90°.", // Ticks
                "Le lettere sfumano con la parete e si riducono se necessario.", // Letters
                "Nascondi la riga superiore per dare più spazio al modello.", // Status
                "Scegli un colore, inserisci il codice o fai clic sul campione.", // Color
                "Tonalità", // Hue
                "Saturazione", // Saturation
                "Luminosità", // Value
                "Automatico", // Auto
                "Misura dalla piastra all’incrocio degli assi AR e DEC.", // Rise
                "Dal pavimento alla sommità del muro fisso.", // RoofWall
                "Altezza della parte verticale che si muove con il tetto.", // Side
                "Pendenza rispetto all’orizzontale. Il tetto piano resta orizzontale.", // Slope
                "Imposta la sezione di travi e sostegni.", // Beam
                "Mostra il nord sul pavimento indipendentemente dalle lettere sul muro.", // Compass
                "L’apertura libera è la corsa meno la sporgenza, fino alla lunghezza dell’edificio.", // Opening
                "Misura dalla fine del tubo al retro della camera.", // Train
                "Ruota il colmo o la pendenza di 90° mantenendo la direzione di scorrimento.", // Turn
                "Scambia i lati alto e basso del tetto a falda unica.", // Reverse
                "In automatico si usa il valore assoluto della latitudine del sito. Disattiva per inserire l’altezza polare.", // Polar
                "Misura dal gomito alla flangia della montatura lungo l’asse polare.", // Arm
                "Fai clic per aprire o chiudere la sezione. Il profilo ricorda le sezioni e la posizione di scorrimento durante la sessione.", // Section
            },
            ["es"] = new[] {
                "El diseño óptico determina el modelo 3D del tubo.", // Design
                "Mide el tubo sin el tren de imagen.", // Length
                "Mide el diámetro exterior del tubo. La apertura óptica se indica aparte.", // Diameter
                "Mide la parte más ancha del cuerpo de la cámara.", // Camera
                "Mide desde el suelo hasta la cara superior de la placa o hasta el codo de la columna inclinada.", // Height
                "En columnas redondas, indica el diámetro. En las demás, mide entre caras opuestas.", // Width
                "Con 0 se calcula el ancho de la base.", // Base
                "Mide desde el suelo hasta el anillo de giro de la cúpula.", // Wall
                "Mide el ancho libre entre los bordes de la ranura.", // Slit
                "0° corresponde al cenit. Los valores negativos terminan antes y los positivos lo sobrepasan.", // End
                "Mide los muros fijos de borde exterior a borde exterior.", // Outside
                "Mide desde el centro del edificio. Un valor negativo invierte el sentido indicado.", // Away
                "Saliente del techo más allá del muro. El trasero reduce la apertura libre.", // Overhang
                "Grosor de la cubierta sin las vigas.", // Thickness
                "Con 0 la longitud sigue el recorrido máximo del techo.", // Track
                "Cada par sostiene los dos rieles. 0 oculta los postes.", // Posts
                "Solo cambia la simulación de esta ventana. Los equipos no se mueven.", // Simulation
                "Encuadra todo el modelo sin cambiar los ajustes.", // Reset
                "Oculta el lado cercano en ambas vistas 3D. Con 0 % se ve todo. El corte sigue a la cámara.", // Fade
                "Las marcas cortas indican 15°, las medianas 45° y las largas 90°.", // Ticks
                "Las letras se atenúan con la pared y se reducen si hace falta.", // Letters
                "Oculta la línea superior para dejar más espacio al modelo.", // Status
                "Elige un color, introduce su código o pulsa la muestra.", // Color
                "Tono", // Hue
                "Saturación", // Saturation
                "Brillo", // Value
                "Automático", // Auto
                "Mide desde la placa hasta el cruce de los ejes AR y DEC.", // Rise
                "Del suelo a la parte superior del muro fijo.", // RoofWall
                "Altura de la parte vertical que se mueve con el techo.", // Side
                "Ángulo respecto a la horizontal. El techo plano se mantiene horizontal.", // Slope
                "Ajusta la sección de vigas y postes.", // Beam
                "Muestra el norte en el suelo independientemente de las letras de la pared.", // Compass
                "La apertura libre es el recorrido menos el saliente, hasta la longitud del edificio.", // Opening
                "Mide desde el extremo del tubo hasta la parte trasera de la cámara.", // Train
                "Gira la cumbrera o pendiente 90° sin cambiar la dirección del movimiento.", // Turn
                "Intercambia los lados alto y bajo del techo a un agua.", // Reverse
                "El modo automático usa el valor absoluto de la latitud del lugar. Desactívalo para introducir la altura polar.", // Polar
                "Mide del codo a la brida de la montura a lo largo del eje polar.", // Arm
                "Pulsa para abrir o cerrar esta sección. El perfil recuerda las secciones y la posición de desplazamiento durante la sesión.", // Section
            },
            ["gl"] = new[] {
                "O deseño óptico determina o modelo 3D do tubo.", // Design
                "Mide o tubo sen o tren de imaxe.", // Length
                "Mide o diámetro exterior do tubo. A apertura óptica indícase á parte.", // Diameter
                "Mide a parte máis ancha do corpo da cámara.", // Camera
                "Mide desde o chan ata a parte superior da placa ou ata o cóbado da columna inclinada.", // Height
                "Para columnas redondas indica o diámetro. Nas demais mide entre caras opostas.", // Width
                "Con 0 calcúlase o ancho da base.", // Base
                "Mide desde o chan ata o anel de xiro da cúpula.", // Wall
                "Mide o ancho libre entre os bordos da fenda.", // Slit
                "0° corresponde ao cénit. Os valores negativos rematan antes e os positivos van máis alá.", // End
                "Mide os muros fixos de bordo exterior a bordo exterior.", // Outside
                "Mide desde o centro do edificio. Un valor negativo inverte o sentido indicado.", // Away
                "Saínte do teito máis alá do muro. O traseiro reduce a apertura libre.", // Overhang
                "Grosor da cuberta sen as vigas.", // Thickness
                "Con 0 a lonxitude segue o percorrido máximo do teito.", // Track
                "Cada par sostén os dous carrís. 0 agocha os postes.", // Posts
                "Só cambia a simulación desta xanela. Os equipos non se moven.", // Simulation
                "Enquadra todo o modelo sen cambiar os axustes.", // Reset
                "Oculta o lado próximo nas dúas vistas 3D. Con 0 % vese todo. O corte segue a cámara.", // Fade
                "As marcas curtas indican 15°, as medias 45° e as longas 90°.", // Ticks
                "As letras esvaecen coa parede e redúcense se cómpre.", // Letters
                "Agocha a liña superior para deixar máis espazo ao modelo.", // Status
                "Escolle unha cor, introduce o código ou preme a mostra.", // Color
                "Ton", // Hue
                "Saturación", // Saturation
                "Brillo", // Value
                "Automático", // Auto
                "Mide desde a placa ata o cruzamento dos eixes AR e DEC.", // Rise
                "Do chan ao alto do muro fixo.", // RoofWall
                "Altura da parte vertical que se move co teito.", // Side
                "Ángulo respecto á horizontal. O teito plano mantense horizontal.", // Slope
                "Axusta a sección de vigas e postes.", // Beam
                "Amosa o norte no chan independentemente das letras da parede.", // Compass
                "A apertura libre é o percorrido menos o saínte, ata a lonxitude do edificio.", // Opening
                "Mide desde o extremo do tubo ata a parte traseira da cámara.", // Train
                "Xira a cumieira ou a pendente 90° sen cambiar a dirección do movemento.", // Turn
                "Intercambia os lados alto e baixo do teito a unha auga.", // Reverse
                "O modo automático usa o valor absoluto da latitude do lugar. Desactívao para indicar a altura polar.", // Polar
                "Mide do cóbado á brida da montura ao longo do eixe polar.", // Arm
                "Preme para abrir ou pechar esta sección. O perfil lembra as seccións e a posición de desprazamento durante a sesión.", // Section
            },
            ["ca"] = new[] {
                "El disseny òptic determina el model 3D del tub.", // Design
                "Mesura el tub sense el tren d’imatge.", // Length
                "Mesura el diàmetre exterior del tub. L’obertura òptica s’indica a part.", // Diameter
                "Mesura la part més ampla del cos de la càmera.", // Camera
                "Mesura des del terra fins a la cara superior de la placa o fins al colze de la columna inclinada.", // Height
                "En columnes rodones indica el diàmetre. A les altres mesura entre cares oposades.", // Width
                "Amb 0 es calcula l’amplada de la base.", // Base
                "Mesura des del terra fins a l’anell de gir de la cúpula.", // Wall
                "Mesura l’amplada lliure entre les vores de l’escletxa.", // Slit
                "0° correspon al zenit. Els valors negatius s’aturen abans i els positius el sobrepassen.", // End
                "Mesura els murs fixos de vora exterior a vora exterior.", // Outside
                "Mesura des del centre de l’edifici. Un valor negatiu inverteix el sentit indicat.", // Away
                "Part de la teulada que sobresurt del mur. El voladís posterior redueix l’obertura lliure.", // Overhang
                "Gruix de la coberta sense les bigues.", // Thickness
                "Amb 0 la longitud segueix el recorregut màxim de la teulada.", // Track
                "Cada parell sosté tots dos rails. 0 amaga els pilars.", // Posts
                "Només canvia la simulació d’aquesta finestra. Els equips no es mouen.", // Simulation
                "Enquadra tot el model sense canviar els ajustos.", // Reset
                "Amaga el costat proper en totes dues vistes 3D. Amb 0 % es veu tot. El tall segueix la càmera.", // Fade
                "Les marques curtes indiquen 15°, les mitjanes 45° i les llargues 90°.", // Ticks
                "Les lletres s’esvaeixen amb la paret i es redueixen si cal.", // Letters
                "Amaga la línia superior per deixar més espai al model.", // Status
                "Tria un color, introdueix el codi o fes clic a la mostra.", // Color
                "To", // Hue
                "Saturació", // Saturation
                "Brillantor", // Value
                "Automàtic", // Auto
                "Mesura de la placa a la intersecció dels eixos AR i DEC.", // Rise
                "Del terra a la part superior del mur fix.", // RoofWall
                "Alçada de la part vertical que es mou amb la teulada.", // Side
                "Angle respecte a l’horitzontal. La coberta plana es manté horitzontal.", // Slope
                "Ajusta la secció de bigues i pilars.", // Beam
                "Mostra el nord a terra independentment de les lletres de la paret.", // Compass
                "L’obertura lliure és el recorregut menys el voladís, fins a la llargada de l’edifici.", // Opening
                "Mesura de l’extrem del tub al darrere de la càmera.", // Train
                "Gira el carener o pendent 90° sense canviar la direcció del moviment.", // Turn
                "Intercanvia els costats alt i baix de la teulada d’un vessant.", // Reverse
                "El mode automàtic usa el valor absolut de la latitud del lloc. Desactiva’l per indicar l’altura polar.", // Polar
                "Mesura del colze a la brida de la muntura seguint l’eix polar.", // Arm
                "Fes clic per obrir o tancar la secció. El perfil recorda les seccions i la posició de desplaçament durant la sessió.", // Section
            },
            ["eu"] = new[] {
                "Diseinu optikoak hodiaren 3D eredua zehazten du.", // Design
                "Neurtu hodia irudi-trenik gabe.", // Length
                "Neurtu hodiaren kanpo-diametroa. Irekidura optikoa bereiz ezartzen da.", // Diameter
                "Neurtu kameraren gorputza punturik zabalenean.", // Camera
                "Neurtu zorutik plakaren goialdera edo zutabe okertuaren ukondoraino.", // Height
                "Zutabe biribiletan erabili diametroa. Bestela, neurtu aurkako bi aurpegien artean.", // Width
                "0 balioarekin oinaren zabalera kalkulatzen da.", // Base
                "Neurtu zorutik kupularen biraketa-eraztunera.", // Wall
                "Neurtu zirrikituaren ertzen arteko zabalera librea.", // Slit
                "0° zenita da. Balio negatiboak lehenago amaitzen dira eta positiboak harago doaz.", // End
                "Neurtu horma finkoak kanpoko ertz batetik bestera.", // Outside
                "Neurtu eraikinaren erditik. Balio negatiboak adierazitako noranzkoa alderantzikatzen du.", // Away
                "Teilatuak hormatik irteten duen zatia. Atzeko hegalak irekidura librea murrizten du.", // Overhang
                "Estalkiaren lodiera haberik gabe.", // Thickness
                "0 balioarekin luzerak teilatuaren gehieneko ibilbideari jarraitzen dio.", // Track
                "Bikote bakoitzak bi errailei eusten die. 0 balioak zutoinak ezkutatzen ditu.", // Posts
                "Leiho honetako simulazioa soilik aldatzen du. Gailuak ez dira mugitzen.", // Simulation
                "Eredu osoa leihoan sartzen du ezarpenak aldatu gabe.", // Reset
                "Hurbileko aldea ezkutatzen du bi 3D ikuspegietan. % 0an dena ikusten da. Ebakiak kamerari jarraitzen dio.", // Fade
                "Marra laburrek 15° adierazten dute, ertainek 45° eta luzeek 90°.", // Ticks
                "Letrak hormarekin batera lausotzen dira eta behar izanez gero txikitzen dira.", // Letters
                "Ezkutatu goiko lerroa ereduari toki gehiago emateko.", // Status
                "Aukeratu kolorea, idatzi kodea edo egin klik laginean.", // Color
                "Ñabardura", // Hue
                "Asetasuna", // Saturation
                "Distira", // Value
                "Automatikoa", // Auto
                "Neurtu plakatik RA eta DEC ardatzen elkargunera.", // Rise
                "Zorutik horma finkoaren goialdera.", // RoofWall
                "Teilatuarekin mugitzen den zati bertikalaren altuera.", // Side
                "Horizontalarekiko angelua. Teilatu lauak horizontal jarraitzen du.", // Slope
                "Habeen eta zutoinen sekzioa ezartzen du.", // Beam
                "Iparra zoruan erakusten du, hormako letretatik aparte.", // Compass
                "Irekidura librea ibilbideari hegala kenduta lortzen da, eraikinaren luzera gehienez.", // Opening
                "Neurtu hodiaren muturretik kameraren atzealdera.", // Train
                "Gailurra edo malda 90° biratzen du mugimenduaren norabidea aldatu gabe.", // Turn
                "Isurialde bakarreko teilatuaren alde altua eta baxua trukatzen ditu.", // Reverse
                "Modu automatikoak latitudearen balio absolutua erabiltzen du. Desaktibatu altuera polarra eskuz sartzeko.", // Polar
                "Neurtu ukondotik munturaren bridara ardatz polarrean zehar.", // Arm
                "Egin klik atala ireki edo ixteko. Profilak atalak eta korritze-posizioa gordetzen ditu saioan zehar.", // Section
            },
            ["pt"] = new[] {
                "O desenho ótico determina o modelo 3D do tubo.", // Design
                "Meça o tubo sem o conjunto de captação de imagem.", // Length
                "Meça o diâmetro exterior do tubo. A abertura ótica é indicada em separado.", // Diameter
                "Meça o corpo da câmara no ponto mais largo.", // Camera
                "Meça do chão ao topo da placa ou à curva da coluna inclinada.", // Height
                "Nas colunas redondas indique o diâmetro. Nas restantes meça entre faces opostas.", // Width
                "Com 0, a largura da base é calculada automaticamente.", // Base
                "Meça do chão ao anel de rotação da cúpula.", // Wall
                "Meça a largura livre entre os bordos da fenda.", // Slit
                "0° indica o zénite. Valores negativos terminam antes e positivos vão além dele.", // End
                "Meça as paredes fixas de uma extremidade exterior à outra.", // Outside
                "Meça a partir do centro do edifício. Um valor negativo inverte o sentido indicado.", // Away
                "Projeção do teto para além da parede. A saliência traseira reduz a abertura livre.", // Overhang
                "Espessura da cobertura sem as vigas.", // Thickness
                "Com 0, o comprimento acompanha o curso máximo do teto.", // Track
                "Cada par suporta os dois carris. 0 oculta os postes.", // Posts
                "Só altera a simulação nesta janela. Os dispositivos não se movem.", // Simulation
                "Enquadra todo o modelo sem alterar as definições.", // Reset
                "Oculta o lado próximo nas duas vistas 3D. Com 0 % vê-se tudo. O corte segue a câmara.", // Fade
                "Os traços curtos indicam 15°, os médios 45° e os longos 90°.", // Ticks
                "As letras esbatem-se com a parede e diminuem se necessário.", // Letters
                "Oculte a linha superior para dar mais espaço ao modelo.", // Status
                "Escolha uma cor, introduza o código ou clique na amostra.", // Color
                "Matiz", // Hue
                "Saturação", // Saturation
                "Brilho", // Value
                "Automático", // Auto
                "Meça da placa à interseção dos eixos AR e DEC.", // Rise
                "Do chão ao topo da parede fixa.", // RoofWall
                "Altura da parte vertical que se move com o teto.", // Side
                "Ângulo em relação à horizontal. O teto plano mantém-se horizontal.", // Slope
                "Ajusta a secção das vigas e dos postes.", // Beam
                "Indica o norte no chão independentemente das letras da parede.", // Compass
                "A abertura livre é o curso menos a saliência, até ao comprimento do edifício.", // Opening
                "Meça da extremidade do tubo à parte de trás da câmara.", // Train
                "Roda a cumeeira ou a inclinação 90° mantendo a direção do movimento.", // Turn
                "Troca os lados alto e baixo do teto de uma água.", // Reverse
                "O modo automático usa o valor absoluto da latitude do local. Desative-o para indicar a altura polar.", // Polar
                "Meça da curva à flange da montagem ao longo do eixo polar.", // Arm
                "Clique para abrir ou fechar a secção. O perfil memoriza as secções e a posição de deslocamento durante a sessão.", // Section
            },
            ["pt-BR"] = new[] {
                "O projeto óptico determina o modelo 3D do tubo.", // Design
                "Meça o tubo sem o conjunto de captura de imagem.", // Length
                "Meça o diâmetro externo do tubo. A abertura óptica é definida separadamente.", // Diameter
                "Meça o corpo da câmera no ponto mais largo.", // Camera
                "Meça do piso ao topo da placa ou até a dobra da coluna inclinada.", // Height
                "Em colunas redondas, informe o diâmetro. Nas demais, meça entre faces opostas.", // Width
                "Com 0, a largura da base é calculada automaticamente.", // Base
                "Meça do piso ao anel de rotação da cúpula.", // Wall
                "Meça a largura livre entre as bordas da fenda.", // Slit
                "0° indica o zênite. Valores negativos terminam antes e positivos vão além dele.", // End
                "Meça as paredes fixas de uma borda externa à outra.", // Outside
                "Meça a partir do centro do prédio. Um valor negativo inverte o sentido indicado.", // Away
                "Parte do teto que avança além da parede. A saliência traseira reduz a abertura livre.", // Overhang
                "Espessura da cobertura sem as vigas.", // Thickness
                "Com 0, o comprimento acompanha o curso máximo do teto.", // Track
                "Cada par sustenta os dois trilhos. 0 oculta os postes.", // Posts
                "Altera apenas a simulação nesta janela. Os dispositivos não se movem.", // Simulation
                "Enquadra todo o modelo sem alterar as configurações.", // Reset
                "Oculta o lado próximo nas duas vistas 3D. Com 0% tudo fica visível. O corte acompanha a câmera.", // Fade
                "Os traços curtos indicam 15°, os médios 45° e os longos 90°.", // Ticks
                "As letras esmaecem com a parede e diminuem se necessário.", // Letters
                "Oculte a linha superior para dar mais espaço ao modelo.", // Status
                "Escolha uma cor, digite o código ou clique na amostra.", // Color
                "Matiz", // Hue
                "Saturação", // Saturation
                "Brilho", // Value
                "Automático", // Auto
                "Meça da placa à interseção dos eixos AR e DEC.", // Rise
                "Do piso ao topo da parede fixa.", // RoofWall
                "Altura da parte vertical que se move com o teto.", // Side
                "Ângulo em relação à horizontal. O teto plano permanece horizontal.", // Slope
                "Ajusta a seção das vigas e dos postes.", // Beam
                "Indica o norte no piso independentemente das letras da parede.", // Compass
                "A abertura livre é o curso menos a saliência, até o comprimento do prédio.", // Opening
                "Meça da extremidade do tubo até a traseira da câmera.", // Train
                "Gira a cumeeira ou a inclinação em 90° sem mudar a direção do movimento.", // Turn
                "Troca os lados alto e baixo do teto de uma água.", // Reverse
                "O modo automático usa o valor absoluto da latitude do local. Desative-o para informar a altura polar.", // Polar
                "Meça da dobra ao flange da montagem ao longo do eixo polar.", // Arm
                "Clique para abrir ou fechar a seção. O perfil memoriza as seções e a posição de rolagem durante a sessão.", // Section
            },
            ["nl"] = new[] {
                "Het optische ontwerp bepaalt het 3D-model van de buis.", // Design
                "Meet de buis zonder de cameratrein.", // Length
                "Meet de buitendiameter van de buis. Stel de optische opening apart in.", // Diameter
                "Meet de camerabehuizing op het breedste punt.", // Camera
                "Meet van de vloer tot de bovenkant van de plaat of tot de knik van de zuil.", // Height
                "Gebruik bij een ronde zuil de diameter. Meet anders tussen tegenoverliggende vlakken.", // Width
                "Bij 0 wordt de voetbreedte berekend.", // Base
                "Meet van de vloer tot de draairing van de koepel.", // Wall
                "Meet de vrije breedte tussen de spleetranden.", // Slit
                "0° is het zenit. Negatieve waarden stoppen ervoor, positieve gaan er voorbij.", // End
                "Meet de vaste muren van buitenrand tot buitenrand.", // Outside
                "Meet vanaf het midden van het gebouw. Een negatieve waarde keert de richting om.", // Away
                "Uitsteek van het dak voorbij de muur. De achterste overstek verkleint de vrije opening.", // Overhang
                "Dikte van de dakplaat zonder balken.", // Thickness
                "Bij 0 volgt de lengte de maximale verplaatsing van het dak.", // Track
                "Elk paar draagt beide rails. 0 verbergt de staanders.", // Posts
                "Verandert alleen de simulatie in dit venster. Apparaten bewegen niet.", // Simulation
                "Brengt het hele model in beeld met behoud van de instellingen.", // Reset
                "Verbergt de nabije kant in beide 3D-beelden. Bij 0% is alles zichtbaar. De doorsnede volgt de camera.", // Fade
                "Korte strepen geven 15° aan, middellange 45° en lange 90°.", // Ticks
                "Letters vervagen met de wand en worden zo nodig kleiner.", // Letters
                "Verberg de bovenste regel voor meer ruimte.", // Status
                "Kies een kleur, voer een code in of klik op het kleurvlak.", // Color
                "Tint", // Hue
                "Verzadiging", // Saturation
                "Helderheid", // Value
                "Automatisch", // Auto
                "Meet van de plaat tot het snijpunt van de RA- en DEC-as.", // Rise
                "Van de vloer tot de bovenkant van de vaste wand.", // RoofWall
                "Hoogte van het verticale deel dat met het dak meebeweegt.", // Side
                "Hoek met het horizontale vlak. Een plat dak blijft vlak.", // Slope
                "Bepaalt de doorsnede van balken en staanders.", // Beam
                "Toont het noorden op de vloer los van de wandletters.", // Compass
                "De vrije opening is de verplaatsing min de overstek, tot de lengte van het gebouw.", // Opening
                "Meet van het buiseinde tot de achterkant van de camera.", // Train
                "Draait nok of helling 90° zonder de rolrichting te wijzigen.", // Turn
                "Verwisselt de hoge en lage kant van het lessenaarsdak.", // Reverse
                "Automatisch gebruikt de absolute breedtegraad van de locatie. Schakel dit uit om de poolhoogte in te voeren.", // Polar
                "Meet vanaf de knik langs de poolas tot de flens van de montering.", // Arm
                "Klik om dit onderdeel te openen of te sluiten. Het profiel onthoudt de onderdelen en de schuifpositie tijdens deze sessie.", // Section
            },
            ["da"] = new[] {
                "Optikken bestemmer tubussens 3D-model.", // Design
                "Mål tubussen uden kamera og tilbehør.", // Length
                "Mål tubussens ydre diameter. Den optiske åbning angives separat.", // Diameter
                "Mål kamerahusets bredeste sted.", // Camera
                "Mål fra gulvet til pladens overside eller til søjlens knæk.", // Height
                "Angiv diameteren for en rund søjle. Mål ellers mellem modstående flader.", // Width
                "Ved 0 beregnes fodens bredde.", // Base
                "Mål fra gulvet til kuplens drejekrans.", // Wall
                "Mål den frie bredde mellem spaltens kanter.", // Slit
                "0° er zenit. Negative værdier stopper før, positive fortsætter forbi.", // End
                "Mål de faste vægge fra yderkant til yderkant.", // Outside
                "Mål fra bygningens midte. En negativ værdi vender retningen.", // Away
                "Tagets fremspring ud over væggen. Det bageste udhæng mindsker den frie åbning.", // Overhang
                "Tagpladens tykkelse uden bjælker.", // Thickness
                "Ved 0 følger længden tagets maksimale vandring.", // Track
                "Hvert par bærer begge skinner. 0 skjuler stolperne.", // Posts
                "Ændrer kun simuleringen i dette vindue. Udstyret bevæger sig ikke.", // Simulation
                "Vis hele modellen igen uden at ændre indstillingerne.", // Reset
                "Skjuler den nærmeste side i begge 3D-visninger. Ved 0 % ses alt. Snittet følger kameraet.", // Fade
                "Korte streger viser 15°, mellemstore 45° og lange 90°.", // Ticks
                "Bogstaverne falmer med væggen og formindskes efter behov.", // Letters
                "Skjul den øverste linje for at få mere plads.", // Status
                "Vælg en farve, indtast en kode eller klik på farvefeltet.", // Color
                "Farvetone", // Hue
                "Mætning", // Saturation
                "Lysstyrke", // Value
                "Automatisk", // Auto
                "Mål fra pladen til skæringen mellem RA- og DEC-aksen.", // Rise
                "Fra gulv til toppen af den faste væg.", // RoofWall
                "Højden på den lodrette del, som følger taget.", // Side
                "Vinkel med vandret. Et fladt tag forbliver vandret.", // Slope
                "Bestemmer bjælkers og stolpers tværsnit.", // Beam
                "Viser nord på gulvet uafhængigt af vægteksten.", // Compass
                "Fri åbning er vandring minus udhæng, højst bygningens længde.", // Opening
                "Mål fra tubussens ende til kameraets bagside.", // Train
                "Drejer ryg eller hældning 90° uden at ændre rulleretningen.", // Turn
                "Bytter høj og lav side på et ensidigt tag.", // Reverse
                "Automatikken bruger stedets absolutte breddegrad. Slå den fra for at indtaste polhøjden.", // Polar
                "Mål fra knækket til monteringsflangen langs polaksen.", // Arm
                "Klik for at åbne eller lukke afsnittet. Profilen husker afsnit og rulleposition under sessionen.", // Section
            },
            ["nb"] = new[] {
                "Optikken bestemmer 3D-modellen av tubusen.", // Design
                "Mål tubusen uten kamera og tilbehør.", // Length
                "Mål tubusens ytre diameter. Den optiske åpningen angis separat.", // Diameter
                "Mål kamerahuset på det bredeste punktet.", // Camera
                "Mål fra gulvet til oversiden av platen eller til knekken på søylen.", // Height
                "Angi diameteren for en rund søyle. Mål ellers mellom motstående flater.", // Width
                "Ved 0 beregnes fotens bredde.", // Base
                "Mål fra gulvet til kuppelens dreiering.", // Wall
                "Mål fri bredde mellom spaltekantene.", // Slit
                "0° er senit. Negative verdier stopper før, positive går forbi.", // End
                "Mål de faste veggene fra ytterkant til ytterkant.", // Outside
                "Mål fra midten av bygningen. En negativ verdi snur retningen.", // Away
                "Hvor langt taket stikker ut fra veggen. Bakre overheng reduserer fri åpning.", // Overhang
                "Takplatens tykkelse uten bjelker.", // Thickness
                "Ved 0 følger lengden takets maksimale vandring.", // Track
                "Hvert par bærer begge skinnene. 0 skjuler stolpene.", // Posts
                "Endrer bare simuleringen i dette vinduet. Utstyret beveger seg ikke.", // Simulation
                "Vis hele modellen igjen uten å endre innstillingene.", // Reset
                "Skjuler den nærmeste siden i begge 3D-visningene. Ved 0 % vises alt. Snittet følger kameraet.", // Fade
                "Korte streker viser 15°, middels lange 45° og lange 90°.", // Ticks
                "Bokstavene falmer med veggen og blir mindre ved behov.", // Letters
                "Skjul den øverste linjen for å få mer plass.", // Status
                "Velg en farge, skriv inn koden eller klikk på fargefeltet.", // Color
                "Fargetone", // Hue
                "Metning", // Saturation
                "Lysstyrke", // Value
                "Automatisk", // Auto
                "Mål fra platen til skjæringen mellom RA- og DEC-aksen.", // Rise
                "Fra gulv til toppen av den faste veggen.", // RoofWall
                "Høyden på den loddrette delen som følger taket.", // Side
                "Vinkel med horisontalen. Et flatt tak forblir vannrett.", // Slope
                "Bestemmer tverrsnittet til bjelker og stolper.", // Beam
                "Viser nord på gulvet uavhengig av veggteksten.", // Compass
                "Fri åpning er vandring minus overheng, maksimalt bygningens lengde.", // Opening
                "Mål fra enden av tubusen til baksiden av kameraet.", // Train
                "Dreier mønet eller hellingen 90° uten å endre rulleretningen.", // Turn
                "Bytter høy og lav side på pulttaket.", // Reverse
                "Automatikk bruker stedets absolutte breddegrad. Slå av for å angi polhøyden.", // Polar
                "Mål fra knekken til monteringsflensen langs polaksen.", // Arm
                "Klikk for å åpne eller lukke delen. Profilen husker delene og rulleposisjonen under økten.", // Section
            },
            ["sv"] = new[] {
                "Optiken bestämmer tubens 3D-modell.", // Design
                "Mät tuben utan kamera och tillbehör.", // Length
                "Mät tubens ytterdiameter. Den optiska öppningen anges separat.", // Diameter
                "Mät kamerahuset där det är som bredast.", // Camera
                "Mät från golvet till plattans översida eller till pelarens böj.", // Height
                "Ange diametern för en rund pelare. Mät annars mellan motstående sidor.", // Width
                "Vid 0 beräknas fotens bredd.", // Base
                "Mät från golvet till kupolens vridring.", // Wall
                "Mät den fria bredden mellan spaltens kanter.", // Slit
                "0° är zenit. Negativa värden stannar före, positiva går förbi.", // End
                "Mät de fasta väggarna från ytterkant till ytterkant.", // Outside
                "Mät från byggnadens mitt. Ett negativt värde vänder riktningen.", // Away
                "Takets utsprång utanför väggen. Det bakre överhänget minskar den fria öppningen.", // Overhang
                "Takskivans tjocklek utan balkar.", // Thickness
                "Vid 0 följer längden takets maximala rörelse.", // Track
                "Varje par bär båda skenorna. 0 döljer stolparna.", // Posts
                "Ändrar bara simuleringen i detta fönster. Utrustningen rör sig inte.", // Simulation
                "Visa hela modellen igen utan att ändra inställningarna.", // Reset
                "Döljer den närmaste sidan i båda 3D-vyerna. Vid 0 % visas allt. Snittet följer kameran.", // Fade
                "Korta streck visar 15°, medellånga 45° och långa 90°.", // Ticks
                "Bokstäverna tonas ned med väggen och förminskas vid behov.", // Letters
                "Dölj översta raden för mer utrymme.", // Status
                "Välj en färg, ange koden eller klicka på färgrutan.", // Color
                "Nyans", // Hue
                "Mättnad", // Saturation
                "Ljusstyrka", // Value
                "Automatiskt", // Auto
                "Mät från plattan till skärningen mellan RA- och DEC-axlarna.", // Rise
                "Från golvet till den fasta väggens överkant.", // RoofWall
                "Höjden på den lodräta del som följer taket.", // Side
                "Vinkel mot horisontalplanet. Ett plant tak förblir vågrätt.", // Slope
                "Bestämmer balkarnas och stolparnas tvärsnitt.", // Beam
                "Visar norr på golvet oberoende av väggtexten.", // Compass
                "Fri öppning är rörelselängd minus överhäng, högst byggnadens längd.", // Opening
                "Mät från tubens ände till kamerans baksida.", // Train
                "Vrider nock eller lutning 90° utan att ändra rullriktningen.", // Turn
                "Byter hög och låg sida på pulpettaket.", // Reverse
                "Automatik använder platsens absoluta latitud. Stäng av den för att ange polhöjden.", // Polar
                "Mät från böjen till monteringsflänsen längs polaxeln.", // Arm
                "Klicka för att öppna eller stänga avsnittet. Profilen minns avsnitten och rullningsläget under sessionen.", // Section
            },
            ["fi"] = new[] {
                "Optinen rakenne määrää putken 3D-mallin.", // Design
                "Mittaa putki ilman kameraa ja lisävarusteita.", // Length
                "Mittaa putken ulkohalkaisija. Optinen aukko asetetaan erikseen.", // Diameter
                "Mittaa kameran runko leveimmästä kohdasta.", // Camera
                "Mittaa lattiasta levyn yläpintaan tai pilarin taitteeseen.", // Height
                "Anna pyöreän pilarin halkaisija. Muuten mittaa vastakkaisten pintojen väli.", // Width
                "Arvo 0 laskee jalan leveyden automaattisesti.", // Base
                "Mittaa lattiasta kuvun kääntörenkaaseen.", // Wall
                "Mittaa raon reunojen vapaa väli.", // Slit
                "0° tarkoittaa zeniittiä. Negatiivinen arvo jää sen alle, positiivinen ylittää sen.", // End
                "Mittaa kiinteät seinät ulkoreunasta ulkoreunaan.", // Outside
                "Mittaa rakennuksen keskeltä. Negatiivinen arvo vaihtaa suunnan.", // Away
                "Katon ulkonema seinän yli. Takauloke pienentää vapaata aukkoa.", // Overhang
                "Kattolevyn paksuus ilman palkkeja.", // Thickness
                "Arvolla 0 pituus vastaa katon enimmäisliikettä.", // Track
                "Pari kannattaa molempia kiskoja. 0 piilottaa tuet.", // Posts
                "Muuttaa vain tämän ikkunan simulaatiota. Laitteet eivät liiku.", // Simulation
                "Sovita koko malli ikkunaan asetuksia muuttamatta.", // Reset
                "Piilottaa lähimmän puolen molemmissa 3D-näkymissä. Arvolla 0 % kaikki näkyy. Leikkaus seuraa kameraa.", // Fade
                "Lyhyet viivat osoittavat 15°, keskipitkät 45° ja pitkät 90°.", // Ticks
                "Kirjaimet haalistuvat seinän mukana ja pienenevät tarvittaessa.", // Letters
                "Piilota ylärivi saadaksesi lisää tilaa.", // Status
                "Valitse väri, kirjoita koodi tai napsauta väriruutua.", // Color
                "Sävy", // Hue
                "Kylläisyys", // Saturation
                "Kirkkaus", // Value
                "Automaattinen", // Auto
                "Mittaa levystä RA- ja DEC-akselien leikkauspisteeseen.", // Rise
                "Lattiasta kiinteän seinän yläreunaan.", // RoofWall
                "Katon mukana liikkuvan pystysuoran osan korkeus.", // Side
                "Kulma vaakatasosta. Tasakatto pysyy vaakasuorassa.", // Slope
                "Määrittää palkkien ja tukien poikkileikkauksen.", // Beam
                "Näyttää pohjoisen lattialla seinätekstistä riippumatta.", // Compass
                "Vapaa aukko on liikevara vähennettynä ulokkeella, enintään rakennuksen pituus.", // Opening
                "Mittaa putken päästä kameran takaosaan.", // Train
                "Kääntää harjaa tai kaltevuutta 90° muuttamatta liikesuuntaa.", // Turn
                "Vaihtaa pulpettikaton korkean ja matalan reunan keskenään.", // Reverse
                "Automatiikka käyttää leveysasteen itseisarvoa. Poista se käytöstä syöttääksesi napakorkeuden.", // Polar
                "Mittaa taitteesta kiinnityslaippaan napa-akselia pitkin.", // Arm
                "Avaa tai sulje osio napsauttamalla. Profiili muistaa osiot ja vierityskohdan istunnon ajan.", // Section
            },
            ["pl"] = new[] {
                "Konstrukcja optyczna określa model 3D tubusu.", // Design
                "Zmierz tubus bez toru fotograficznego.", // Length
                "Zmierz zewnętrzną średnicę tubusu. Aperturę podaj oddzielnie.", // Diameter
                "Zmierz obudowę kamery w najszerszym miejscu.", // Camera
                "Mierz od podłogi do górnej powierzchni płyty lub do zagięcia kolumny.", // Height
                "Dla okrągłej kolumny podaj średnicę, dla pozostałych odległość między przeciwległymi ściankami.", // Width
                "Przy 0 szerokość podstawy jest obliczana automatycznie.", // Base
                "Mierz od podłogi do pierścienia obrotowego kopuły.", // Wall
                "Zmierz wolną szerokość między krawędziami szczeliny.", // Slit
                "0° oznacza zenit. Wartości ujemne kończą szczelinę przed nim, dodatnie za nim.", // End
                "Zmierz stałe ściany między zewnętrznymi krawędziami.", // Outside
                "Mierz od środka budynku. Wartość ujemna odwraca kierunek.", // Away
                "Wysunięcie dachu poza ścianę. Tylny okap zmniejsza wolny otwór.", // Overhang
                "Grubość pokrycia bez belek.", // Thickness
                "Przy 0 długość odpowiada maksymalnemu przesuwowi dachu.", // Track
                "Każda para podpiera obie szyny. 0 ukrywa słupy.", // Posts
                "Zmienia tylko symulację w tym oknie. Urządzenia pozostają nieruchome.", // Simulation
                "Dopasuj cały model do okna bez zmiany ustawień.", // Reset
                "Ukrywa bliższą stronę w obu widokach 3D. Przy 0% widać całość. Przekrój podąża za kamerą.", // Fade
                "Krótkie kreski oznaczają 15°, średnie 45°, a długie 90°.", // Ticks
                "Litery zanikają wraz ze ścianą i w razie potrzeby są zmniejszane.", // Letters
                "Ukryj górny wiersz, aby uzyskać więcej miejsca.", // Status
                "Wybierz kolor, wpisz kod lub kliknij próbkę.", // Color
                "Odcień", // Hue
                "Nasycenie", // Saturation
                "Jasność", // Value
                "Automatycznie", // Auto
                "Mierz od płyty do przecięcia osi RA i DEC.", // Rise
                "Od podłogi do górnej krawędzi stałej ściany.", // RoofWall
                "Wysokość pionowej części przesuwanej z dachem.", // Side
                "Kąt do poziomu. Dach płaski pozostaje poziomy.", // Slope
                "Ustawia przekrój belek i słupów.", // Beam
                "Wskazuje północ na podłodze niezależnie od liter na ścianie.", // Compass
                "Wolny otwór to przesuw minus okap, maksymalnie długość budynku.", // Opening
                "Mierz od końca tubusu do tylnej ścianki kamery.", // Train
                "Obraca kalenicę lub spadek o 90° bez zmiany kierunku przesuwu.", // Turn
                "Zamienia wysoką i niską krawędź dachu jednospadowego.", // Reverse
                "Tryb automatyczny używa wartości bezwzględnej szerokości geograficznej. Wyłącz go, aby podać wysokość bieguna.", // Polar
                "Mierz od zagięcia do kołnierza montażu wzdłuż osi polarnej.", // Arm
                "Kliknij, aby rozwinąć lub zwinąć sekcję. Profil zapamiętuje sekcje i pozycję przewijania na czas sesji.", // Section
            },
            ["cs"] = new[] {
                "Optická soustava určuje 3D model tubusu.", // Design
                "Změřte tubus bez zobrazovací sestavy.", // Length
                "Změřte vnější průměr tubusu. Apertura se zadává zvlášť.", // Diameter
                "Změřte tělo kamery v nejširším místě.", // Camera
                "Měřte od podlahy k horní straně desky nebo po ohyb pilíře.", // Height
                "U kulatého pilíře zadejte průměr, jinak vzdálenost protilehlých stěn.", // Width
                "Při 0 se šířka patky vypočte automaticky.", // Base
                "Měřte od podlahy k otočnému prstenci kopule.", // Wall
                "Změřte volnou šířku mezi okraji štěrbiny.", // Slit
                "0° je zenit. Záporné hodnoty končí před ním, kladné za ním.", // End
                "Změřte pevné stěny od vnějšího okraje k vnějšímu okraji.", // Outside
                "Měřte od středu budovy. Záporná hodnota obrátí směr.", // Away
                "Přesah střechy za stěnu. Zadní přesah zmenšuje volný otvor.", // Overhang
                "Tloušťka krytiny bez trámů.", // Thickness
                "Při 0 odpovídá délka maximálnímu posuvu střechy.", // Track
                "Každý pár podpírá obě kolejnice. 0 skryje sloupky.", // Posts
                "Mění jen simulaci v tomto okně. Zařízení se nepohnou.", // Simulation
                "Přizpůsobí celý model oknu bez změny nastavení.", // Reset
                "Skryje bližší stranu v obou 3D pohledech. Při 0 % je vidět vše. Řez sleduje kameru.", // Fade
                "Krátké čárky značí 15°, střední 45° a dlouhé 90°.", // Ticks
                "Písmena blednou se stěnou a podle potřeby se zmenší.", // Letters
                "Skrytím horního řádku získáte více místa.", // Status
                "Vyberte barvu, zadejte kód nebo klikněte na vzorek.", // Color
                "Odstín", // Hue
                "Sytost", // Saturation
                "Jas", // Value
                "Automaticky", // Auto
                "Měřte od desky k průsečíku os RA a DEC.", // Rise
                "Od podlahy k horní hraně pevné stěny.", // RoofWall
                "Výška svislé části pohybující se se střechou.", // Side
                "Úhel vůči vodorovné rovině. Plochá střecha zůstává vodorovná.", // Slope
                "Určuje průřez trámů a sloupků.", // Beam
                "Ukazuje sever na podlaze nezávisle na nápisech na stěně.", // Compass
                "Volný otvor je posuv minus přesah, nejvýše délka budovy.", // Opening
                "Měřte od konce tubusu k zadní straně kamery.", // Train
                "Otočí hřeben nebo sklon o 90° bez změny směru posuvu.", // Turn
                "Zamění vyšší a nižší stranu pultové střechy.", // Reverse
                "Automatika používá absolutní hodnotu zeměpisné šířky. Pro ruční zadání výšky pólu ji vypněte.", // Polar
                "Měřte od ohybu k přírubě montáže podél polární osy.", // Arm
                "Kliknutím oddíl rozbalíte nebo sbalíte. Profil si po dobu relace pamatuje oddíly a polohu posunu.", // Section
            },
            ["sk"] = new[] {
                "Optická sústava určuje 3D model tubusu.", // Design
                "Zmerajte tubus bez snímacej zostavy.", // Length
                "Zmerajte vonkajší priemer tubusu. Apertúra sa zadáva samostatne.", // Diameter
                "Zmerajte telo kamery v najširšom mieste.", // Camera
                "Merajte od podlahy po hornú stranu dosky alebo po ohyb piliera.", // Height
                "Pri okrúhlom pilieri zadajte priemer, inak vzdialenosť protiľahlých stien.", // Width
                "Pri 0 sa šírka základne vypočíta automaticky.", // Base
                "Merajte od podlahy po otočný prstenec kupoly.", // Wall
                "Zmerajte voľnú šírku medzi okrajmi štrbiny.", // Slit
                "0° je zenit. Záporné hodnoty končia pred ním, kladné za ním.", // End
                "Zmerajte pevné steny od vonkajšieho okraja po vonkajší okraj.", // Outside
                "Merajte od stredu budovy. Záporná hodnota obráti smer.", // Away
                "Presah strechy za stenu. Zadný presah zmenšuje voľný otvor.", // Overhang
                "Hrúbka krytiny bez trámov.", // Thickness
                "Pri 0 dĺžka zodpovedá maximálnemu posuvu strechy.", // Track
                "Každý pár podopiera obe koľajnice. 0 skryje stĺpiky.", // Posts
                "Mení iba simuláciu v tomto okne. Zariadenia sa nepohnú.", // Simulation
                "Prispôsobí celý model oknu bez zmeny nastavení.", // Reset
                "Skryje bližšiu stranu v oboch 3D pohľadoch. Pri 0 % vidno všetko. Rez sleduje kameru.", // Fade
                "Krátke čiarky značia 15°, stredné 45° a dlhé 90°.", // Ticks
                "Písmená blednú so stenou a podľa potreby sa zmenšia.", // Letters
                "Skrytím horného riadka získate viac miesta.", // Status
                "Vyberte farbu, zadajte kód alebo kliknite na vzorku.", // Color
                "Odtieň", // Hue
                "Sýtosť", // Saturation
                "Jas", // Value
                "Automaticky", // Auto
                "Merajte od dosky k priesečníku osí RA a DEC.", // Rise
                "Od podlahy po horný okraj pevnej steny.", // RoofWall
                "Výška zvislej časti pohybujúcej sa so strechou.", // Side
                "Uhol voči vodorovnej rovine. Plochá strecha zostane vodorovná.", // Slope
                "Určuje prierez trámov a stĺpikov.", // Beam
                "Ukazuje sever na podlahe nezávisle od nápisov na stene.", // Compass
                "Voľný otvor je posuv mínus presah, najviac dĺžka budovy.", // Opening
                "Merajte od konca tubusu po zadnú stranu kamery.", // Train
                "Otočí hrebeň alebo sklon o 90° bez zmeny smeru posuvu.", // Turn
                "Vymení vyššiu a nižšiu stranu pultovej strechy.", // Reverse
                "Automatika používa absolútnu hodnotu zemepisnej šírky. Pre ručné zadanie výšky pólu ju vypnite.", // Polar
                "Merajte od ohybu po prírubu montáže pozdĺž polárnej osi.", // Arm
                "Kliknutím sekciu rozbalíte alebo zbalíte. Profil si počas relácie pamätá sekcie a polohu posunu.", // Section
            },
            ["hr"] = new[] {
                "Optička izvedba određuje 3D model cijevi.", // Design
                "Izmjerite cijev bez sklopa za snimanje.", // Length
                "Izmjerite vanjski promjer cijevi. Optički otvor zadaje se zasebno.", // Diameter
                "Izmjerite najširi dio kućišta kamere.", // Camera
                "Mjerite od poda do vrha ploče ili do pregiba stupa.", // Height
                "Za okrugli stup unesite promjer, inače razmak suprotnih ploha.", // Width
                "Pri 0 širina podnožja računa se automatski.", // Base
                "Mjerite od poda do okretnog prstena kupole.", // Wall
                "Izmjerite slobodnu širinu između rubova proreza.", // Slit
                "0° je zenit. Negativne vrijednosti završavaju prije njega, pozitivne iza.", // End
                "Izmjerite fiksne zidove od vanjskog ruba do vanjskog ruba.", // Outside
                "Mjerite od sredine zgrade. Negativna vrijednost obrće smjer.", // Away
                "Dio krova izvan zida. Stražnji prevjes smanjuje slobodan otvor.", // Overhang
                "Debljina krovne ploče bez greda.", // Thickness
                "Pri 0 duljina prati najveći pomak krova.", // Track
                "Svaki par nosi obje tračnice. 0 skriva stupove.", // Posts
                "Mijenja samo simulaciju u ovom prozoru. Uređaji se ne pomiču.", // Simulation
                "Prilagođava cijeli model prozoru bez promjene postavki.", // Reset
                "Skriva bližu stranu u oba 3D prikaza. Pri 0 % vidi se sve. Presjek prati kameru.", // Fade
                "Kratke crte označuju 15°, srednje 45°, duge 90°.", // Ticks
                "Slova blijede sa zidom i smanjuju se po potrebi.", // Letters
                "Sakrijte gornji redak za više prostora.", // Status
                "Odaberite boju, unesite kod ili kliknite uzorak.", // Color
                "Nijansa", // Hue
                "Zasićenost", // Saturation
                "Svjetlina", // Value
                "Automatski", // Auto
                "Mjerite od ploče do sjecišta osi RA i DEC.", // Rise
                "Od poda do vrha fiksnog zida.", // RoofWall
                "Visina okomitog dijela koji se pomiče s krovom.", // Side
                "Kut prema vodoravnoj ravnini. Ravni krov ostaje vodoravan.", // Slope
                "Određuje presjek greda i stupova.", // Beam
                "Pokazuje sjever na podu neovisno o natpisima na zidu.", // Compass
                "Slobodan otvor je pomak umanjen za prevjes, najviše duljina zgrade.", // Opening
                "Mjerite od kraja cijevi do stražnje strane kamere.", // Train
                "Zakreće sljeme ili nagib za 90° bez promjene smjera pomicanja.", // Turn
                "Zamjenjuje višu i nižu stranu jednostrešnog krova.", // Reverse
                "Automatika koristi apsolutnu geografsku širinu. Isključite je za ručni unos visine pola.", // Polar
                "Mjerite od pregiba do prirubnice montaže duž polarne osi.", // Arm
                "Kliknite za otvaranje ili zatvaranje odjeljka. Profil pamti odjeljke i položaj pomicanja tijekom sesije.", // Section
            },
            ["hu"] = new[] {
                "Az optikai felépítés határozza meg a tubus 3D modelljét.", // Design
                "A tubust a képrögzítő egység nélkül mérje.", // Length
                "A tubus külső átmérőjét mérje. Az optikai nyílás külön adható meg.", // Diameter
                "A kameraház legszélesebb részét mérje.", // Camera
                "A padlótól a lemez tetejéig vagy az oszlop töréspontjáig mérjen.", // Height
                "Kerek oszlopnál az átmérőt, egyébként a szemközti lapok távolságát adja meg.", // Width
                "0 esetén a talp szélessége automatikus.", // Base
                "A padlótól a kupola forgógyűrűjéig mérjen.", // Wall
                "Mérje meg a rés szélei közötti szabad távolságot.", // Slit
                "0° a zenit. Negatív értéknél előtte, pozitívnál utána ér véget a rés.", // End
                "A rögzített falak külső szélei között mérjen.", // Outside
                "Az épület közepétől mérjen. A negatív érték megfordítja az irányt.", // Away
                "A tető falon túlnyúló része. A hátsó túlnyúlás csökkenti a szabad nyílást.", // Overhang
                "A tetőlemez vastagsága gerendák nélkül.", // Thickness
                "0 esetén a hossz a tető teljes útját követi.", // Track
                "Egy pár mindkét sínt tartja. 0 elrejti a támaszokat.", // Posts
                "Csak az ablak szimulációját módosítja. Az eszközök nem mozdulnak el.", // Simulation
                "A teljes modell az ablakba illeszkedik, a beállítások megmaradnak.", // Reset
                "Mindkét 3D nézetben elrejti a közeli oldalt. 0%-nál minden látszik. A metszet követi a kamerát.", // Fade
                "A rövid vonalak 15°, a közepesek 45°, a hosszúak 90° lépést jelölnek.", // Ticks
                "A betűk a fallal együtt halványulnak és szükség esetén kisebbek lesznek.", // Letters
                "Több helyért rejtse el a felső sort.", // Status
                "Válasszon színt, írjon be kódot vagy kattintson a mintára.", // Color
                "Árnyalat", // Hue
                "Telítettség", // Saturation
                "Fényerő", // Value
                "Automatikus", // Auto
                "A lemeztől az RA és DEC tengely metszéspontjáig mérjen.", // Rise
                "A padlótól az álló fal tetejéig.", // RoofWall
                "A tetővel együtt mozgó függőleges rész magassága.", // Side
                "A vízszintessel bezárt szög. A lapostető vízszintes marad.", // Slope
                "A gerendák és oszlopok keresztmetszetét állítja.", // Beam
                "A padlón jelzi északot a falfeliratoktól függetlenül.", // Compass
                "A szabad nyílás az elmozdulás mínusz a túlnyúlás, legfeljebb az épület hossza.", // Opening
                "A tubus végétől a kamera hátuljáig mérjen.", // Train
                "A gerincet vagy lejtést 90°-kal elforgatja a mozgásirány megváltoztatása nélkül.", // Turn
                "Felcseréli a félnyeregtető magas és alacsony oldalát.", // Reverse
                "Az automatikus mód a földrajzi szélesség abszolút értékét használja. Kézi pólusmagassághoz kapcsolja ki.", // Polar
                "A törésponttól a mechanika karimájáig mérjen a pólustengely mentén.", // Arm
                "Kattintson a szakasz megnyitásához vagy bezárásához. A profil a munkamenet során megjegyzi a szakaszokat és a görgetés helyét.", // Section
            },
            ["ro"] = new[] {
                "Tipul optic determină modelul 3D al tubului.", // Design
                "Măsurați tubul fără ansamblul de captură.", // Length
                "Măsurați diametrul exterior al tubului. Apertura se introduce separat.", // Diameter
                "Măsurați carcasa camerei în punctul cel mai lat.", // Camera
                "Măsurați de la podea până la partea de sus a plăcii sau până la cotul coloanei.", // Height
                "Pentru o coloană rotundă indicați diametrul, altfel distanța dintre fețele opuse.", // Width
                "La 0 lățimea bazei se calculează automat.", // Base
                "Măsurați de la podea până la inelul de rotație al cupolei.", // Wall
                "Măsurați lățimea liberă între marginile fantei.", // Slit
                "0° indică zenitul. Valorile negative se opresc înainte, cele pozitive îl depășesc.", // End
                "Măsurați pereții ficși între marginile exterioare.", // Outside
                "Măsurați din centrul clădirii. O valoare negativă inversează sensul.", // Away
                "Partea acoperișului care depășește peretele. Surplomba din spate reduce deschiderea liberă.", // Overhang
                "Grosimea învelitorii fără grinzi.", // Thickness
                "La 0 lungimea urmează cursa maximă a acoperișului.", // Track
                "O pereche susține ambele șine. 0 ascunde stâlpii.", // Posts
                "Schimbă doar simularea din această fereastră. Echipamentele rămân pe loc.", // Simulation
                "Încadrează întregul model fără a schimba setările.", // Reset
                "Ascunde partea apropiată în ambele vederi 3D. La 0 % se vede tot. Secțiunea urmărește camera.", // Fade
                "Liniile scurte indică 15°, cele medii 45°, iar cele lungi 90°.", // Ticks
                "Literele se estompează odată cu peretele și se micșorează la nevoie.", // Letters
                "Ascundeți rândul de sus pentru mai mult spațiu.", // Status
                "Alegeți o culoare, introduceți codul sau faceți clic pe mostră.", // Color
                "Nuanță", // Hue
                "Saturație", // Saturation
                "Luminozitate", // Value
                "Automat", // Auto
                "Măsurați de la placă la intersecția axelor RA și DEC.", // Rise
                "De la podea la partea de sus a peretelui fix.", // RoofWall
                "Înălțimea părții verticale care se mișcă odată cu acoperișul.", // Side
                "Unghi față de orizontală. Acoperișul plat rămâne orizontal.", // Slope
                "Stabilește secțiunea grinzilor și a stâlpilor.", // Beam
                "Arată nordul pe podea independent de literele de pe perete.", // Compass
                "Deschiderea liberă este cursa minus surplomba, cel mult lungimea clădirii.", // Opening
                "Măsurați de la capătul tubului la spatele camerei.", // Train
                "Rotește coama sau panta cu 90° fără a schimba direcția deplasării.", // Turn
                "Inversează laturile înaltă și joasă ale acoperișului într-o apă.", // Reverse
                "Modul automat folosește valoarea absolută a latitudinii. Dezactivați-l pentru a introduce altitudinea polară.", // Polar
                "Măsurați de la cot la flanșa monturii de-a lungul axei polare.", // Arm
                "Faceți clic pentru a deschide sau închide secțiunea. Profilul reține secțiunile și poziția de derulare pe durata sesiunii.", // Section
            },
            ["bg"] = new[] {
                "Оптичната схема определя 3D модела на тръбата.", // Design
                "Измерете тръбата без снимачния модул.", // Length
                "Измерете външния диаметър на тръбата. Апертурата се задава отделно.", // Diameter
                "Измерете корпуса на камерата в най-широката точка.", // Camera
                "Мерете от пода до горната страна на плочата или до извивката на колоната.", // Height
                "За кръгла колона задайте диаметъра, иначе разстоянието между срещуположните страни.", // Width
                "При 0 ширината на основата се изчислява автоматично.", // Base
                "Мерете от пода до въртящия пръстен на купола.", // Wall
                "Измерете свободната ширина между краищата на процепа.", // Slit
                "0° е зенитът. Отрицателните стойности спират преди него, положителните го надхвърлят.", // End
                "Измерете неподвижните стени от външен до външен ръб.", // Outside
                "Мерете от центъра на сградата. Отрицателна стойност обръща посоката.", // Away
                "Издадената част на покрива. Задната стреха намалява свободния отвор.", // Overhang
                "Дебелина на покритието без гредите.", // Thickness
                "При 0 дължината следва максималния ход на покрива.", // Track
                "Всяка двойка поддържа и двете релси. 0 скрива опорите.", // Posts
                "Променя само симулацията в този прозорец. Уредите не се движат.", // Simulation
                "Побира целия модел в прозореца без промяна на настройките.", // Reset
                "Скрива близката страна и в двата 3D изгледа. При 0% се вижда всичко. Разрезът следва камерата.", // Fade
                "Късите черти означават 15°, средните 45°, дългите 90°.", // Ticks
                "Буквите избледняват със стената и се смаляват при нужда.", // Letters
                "Скрийте горния ред за повече място.", // Status
                "Изберете цвят, въведете код или щракнете върху мострата.", // Color
                "Оттенък", // Hue
                "Наситеност", // Saturation
                "Яркост", // Value
                "Автоматично", // Auto
                "Мерете от плочата до пресечната точка на осите RA и DEC.", // Rise
                "От пода до горния ръб на неподвижната стена.", // RoofWall
                "Височина на вертикалната част, която се движи с покрива.", // Side
                "Ъгъл спрямо хоризонта. Плоският покрив остава хоризонтален.", // Slope
                "Определя сечението на гредите и опорите.", // Beam
                "Показва север на пода независимо от надписите на стената.", // Compass
                "Свободният отвор е ходът минус стрехата, най-много дължината на сградата.", // Opening
                "Мерете от края на тръбата до гърба на камерата.", // Train
                "Завърта билото или наклона на 90° без промяна на посоката на движение.", // Turn
                "Разменя високата и ниската страна на едноскатния покрив.", // Reverse
                "Автоматичният режим използва абсолютната географска ширина. Изключете го за ръчно задаване на височината на полюса.", // Polar
                "Мерете от извивката до фланеца на монтировката по полярната ос.", // Arm
                "Щракнете за отваряне или затваряне на раздела. Профилът запомня разделите и позицията на превъртане за текущата сесия.", // Section
            },
            ["ru"] = new[] {
                "Оптическая схема определяет 3D-модель трубы.", // Design
                "Измерьте трубу без съёмочного тракта.", // Length
                "Измерьте наружный диаметр трубы. Апертура задаётся отдельно.", // Diameter
                "Измерьте корпус камеры в самом широком месте.", // Camera
                "Измеряйте от пола до верха плиты или до изгиба колонны.", // Height
                "Для круглой колонны укажите диаметр, для гранёной — расстояние между противоположными гранями.", // Width
                "При 0 ширина основания рассчитывается автоматически.", // Base
                "Измеряйте от пола до поворотного кольца купола.", // Wall
                "Измерьте свободную ширину между краями щели.", // Slit
                "0° соответствует зениту. Отрицательное значение заканчивает щель до зенита, положительное — за ним.", // End
                "Измерьте неподвижные стены по наружным краям.", // Outside
                "Отсчёт от центра здания. Отрицательное значение меняет направление на обратное.", // Away
                "Выступ крыши за стену. Задний свес уменьшает свободный проём.", // Overhang
                "Толщина кровли без балок.", // Thickness
                "При 0 длина равна полному ходу крыши.", // Track
                "Каждая пара поддерживает обе направляющие. 0 скрывает стойки.", // Posts
                "Изменяется только имитация в этом окне. Оборудование остаётся неподвижным.", // Simulation
                "Вписывает всю модель в окно, сохраняя настройки.", // Reset
                "Скрывает ближнюю сторону в обоих 3D-видах. При 0 % видно всё. Сечение следует за камерой.", // Fade
                "Короткие штрихи отмечают 15°, средние 45°, длинные 90°.", // Ticks
                "Буквы бледнеют вместе со стеной и при необходимости уменьшаются.", // Letters
                "Скройте верхнюю строку, чтобы освободить место.", // Status
                "Выберите цвет, введите код или нажмите на образец.", // Color
                "Оттенок", // Hue
                "Насыщенность", // Saturation
                "Яркость", // Value
                "Автоматически", // Auto
                "Измеряйте от плиты до пересечения осей RA и DEC.", // Rise
                "От пола до верха неподвижной стены.", // RoofWall
                "Высота вертикальной части, движущейся вместе с крышей.", // Side
                "Угол к горизонтали. Плоская крыша остаётся горизонтальной.", // Slope
                "Задаёт сечение балок и стоек.", // Beam
                "Показывает север на полу независимо от надписей на стене.", // Compass
                "Свободный проём равен ходу минус свес, максимум длина здания.", // Opening
                "Измеряйте от торца трубы до задней стенки камеры.", // Train
                "Поворачивает конёк или скат на 90°, сохраняя направление движения.", // Turn
                "Меняет местами высокую и низкую стороны односкатной крыши.", // Reverse
                "Автоматически используется модуль широты места. Отключите этот режим для ручного ввода высоты полюса.", // Polar
                "Измеряйте от изгиба до фланца монтировки вдоль полярной оси.", // Arm
                "Щёлкните, чтобы развернуть или свернуть раздел. Профиль запоминает разделы и положение прокрутки до конца сеанса.", // Section
            },
            ["uk"] = new[] {
                "Оптична схема визначає 3D-модель труби.", // Design
                "Виміряйте трубу без знімального тракту.", // Length
                "Виміряйте зовнішній діаметр труби. Апертуру задайте окремо.", // Diameter
                "Виміряйте корпус камери в найширшому місці.", // Camera
                "Міряйте від підлоги до верху плити або до згину колони.", // Height
                "Для круглої колони вкажіть діаметр, для гранчастої — відстань між протилежними гранями.", // Width
                "За 0 ширина основи розраховується автоматично.", // Base
                "Міряйте від підлоги до поворотного кільця купола.", // Wall
                "Виміряйте вільну ширину між краями щілини.", // Slit
                "0° відповідає зеніту. Від’ємні значення завершують щілину перед зенітом, додатні — за ним.", // End
                "Виміряйте нерухомі стіни між зовнішніми краями.", // Outside
                "Відлік від центру будівлі. Від’ємне значення змінює напрямок на протилежний.", // Away
                "Виступ даху за стіну. Задній звис зменшує вільний отвір.", // Overhang
                "Товщина покрівлі без балок.", // Thickness
                "За 0 довжина дорівнює повному ходу даху.", // Track
                "Кожна пара підтримує обидві напрямні. 0 приховує стійки.", // Posts
                "Змінює лише імітацію в цьому вікні. Обладнання не рухається.", // Simulation
                "Уміщує всю модель у вікні зі збереженням налаштувань.", // Reset
                "Приховує ближній бік в обох 3D-виглядах. За 0 % видно все. Переріз слідує за камерою.", // Fade
                "Короткі риски позначають 15°, середні 45°, довгі 90°.", // Ticks
                "Літери тьмяніють разом зі стіною й за потреби зменшуються.", // Letters
                "Приховайте верхній рядок, щоб звільнити місце.", // Status
                "Виберіть колір, введіть код або натисніть на зразок.", // Color
                "Відтінок", // Hue
                "Насиченість", // Saturation
                "Яскравість", // Value
                "Автоматично", // Auto
                "Міряйте від плити до перетину осей RA та DEC.", // Rise
                "Від підлоги до верху нерухомої стіни.", // RoofWall
                "Висота вертикальної частини, що рухається разом з дахом.", // Side
                "Кут до горизонталі. Плоский дах залишається горизонтальним.", // Slope
                "Задає переріз балок і стійок.", // Beam
                "Показує північ на підлозі незалежно від написів на стіні.", // Compass
                "Вільний отвір дорівнює ходу мінус звис, щонайбільше довжині будівлі.", // Opening
                "Міряйте від торця труби до задньої стінки камери.", // Train
                "Повертає гребінь або схил на 90°, зберігаючи напрямок руху.", // Turn
                "Міняє місцями високий і низький боки односхилого даху.", // Reverse
                "Автоматично використовується модуль широти місця. Вимкніть цей режим для ручного введення висоти полюса.", // Polar
                "Міряйте від згину до фланця монтування вздовж полярної осі.", // Arm
                "Клацніть, щоб розгорнути або згорнути розділ. Профіль запам’ятовує розділи та положення прокручування до кінця сеансу.", // Section
            },
            ["el"] = new[] {
                "Η οπτική σχεδίαση καθορίζει το τρισδιάστατο μοντέλο του σωλήνα.", // Design
                "Μετρήστε τον σωλήνα χωρίς το σύστημα λήψης.", // Length
                "Μετρήστε την εξωτερική διάμετρο του σωλήνα. Το άνοιγμα ορίζεται χωριστά.", // Diameter
                "Μετρήστε το πλατύτερο σημείο του σώματος της κάμερας.", // Camera
                "Μετρήστε από το δάπεδο έως το πάνω μέρος της πλάκας ή την καμπή του πυλώνα.", // Height
                "Στον κυκλικό πυλώνα δώστε τη διάμετρο, αλλιώς την απόσταση απέναντι πλευρών.", // Width
                "Με 0 το πλάτος της βάσης υπολογίζεται αυτόματα.", // Base
                "Μετρήστε από το δάπεδο έως τον δακτύλιο περιστροφής του θόλου.", // Wall
                "Μετρήστε το καθαρό πλάτος ανάμεσα στις άκρες της σχισμής.", // Slit
                "Οι 0° είναι το ζενίθ. Αρνητικές τιμές σταματούν πριν από αυτό, θετικές το ξεπερνούν.", // End
                "Μετρήστε τους σταθερούς τοίχους μεταξύ των εξωτερικών άκρων.", // Outside
                "Μετρήστε από το κέντρο του κτιρίου. Αρνητική τιμή αντιστρέφει την κατεύθυνση.", // Away
                "Προεξοχή της στέγης πέρα από τον τοίχο. Η πίσω προεξοχή μειώνει το καθαρό άνοιγμα.", // Overhang
                "Πάχος της στέγης χωρίς τις δοκούς.", // Thickness
                "Με 0 το μήκος ακολουθεί τη μέγιστη διαδρομή της στέγης.", // Track
                "Κάθε ζεύγος στηρίζει και τις δύο ράγες. Το 0 κρύβει τους στύλους.", // Posts
                "Αλλάζει μόνο την προσομοίωση σε αυτό το παράθυρο. Οι συσκευές δεν κινούνται.", // Simulation
                "Προσαρμόζει όλο το μοντέλο στο παράθυρο διατηρώντας τις ρυθμίσεις.", // Reset
                "Κρύβει την κοντινή πλευρά και στις δύο προβολές 3D. Στο 0% φαίνονται όλα. Η τομή ακολουθεί την κάμερα.", // Fade
                "Οι μικρές γραμμές δείχνουν 15°, οι μεσαίες 45° και οι μεγάλες 90°.", // Ticks
                "Τα γράμματα ξεθωριάζουν μαζί με τον τοίχο και μικραίνουν αν χρειάζεται.", // Letters
                "Κρύψτε την επάνω γραμμή για περισσότερο χώρο.", // Status
                "Επιλέξτε χρώμα, πληκτρολογήστε κωδικό ή πατήστε το δείγμα.", // Color
                "Απόχρωση", // Hue
                "Κορεσμός", // Saturation
                "Φωτεινότητα", // Value
                "Αυτόματα", // Auto
                "Μετρήστε από την πλάκα έως την τομή των αξόνων RA και DEC.", // Rise
                "Από το δάπεδο έως την κορυφή του σταθερού τοίχου.", // RoofWall
                "Ύψος του κατακόρυφου τμήματος που κινείται με τη στέγη.", // Side
                "Γωνία ως προς το οριζόντιο επίπεδο. Η επίπεδη στέγη παραμένει οριζόντια.", // Slope
                "Ορίζει τη διατομή δοκών και στύλων.", // Beam
                "Δείχνει τον βορρά στο δάπεδο ανεξάρτητα από τα γράμματα στον τοίχο.", // Compass
                "Το καθαρό άνοιγμα είναι η διαδρομή μείον την προεξοχή, έως το μήκος του κτιρίου.", // Opening
                "Μετρήστε από το άκρο του σωλήνα έως το πίσω μέρος της κάμερας.", // Train
                "Στρέφει τον κορφιά ή την κλίση κατά 90° χωρίς αλλαγή κατεύθυνσης κίνησης.", // Turn
                "Αντιστρέφει την ψηλή και τη χαμηλή πλευρά της μονόριχτης στέγης.", // Reverse
                "Η αυτόματη λειτουργία χρησιμοποιεί την απόλυτη τιμή του γεωγραφικού πλάτους. Απενεργοποιήστε τη για χειροκίνητη εισαγωγή ύψους πόλου.", // Polar
                "Μετρήστε από την καμπή έως τη φλάντζα της στήριξης κατά μήκος του πολικού άξονα.", // Arm
                "Κάντε κλικ για άνοιγμα ή κλείσιμο της ενότητας. Το προφίλ θυμάται τις ενότητες και τη θέση κύλισης κατά τη συνεδρία.", // Section
            },
            ["tr"] = new[] {
                "Optik tasarım tüpün 3B modelini belirler.", // Design
                "Tüpü görüntüleme donanımı olmadan ölçün.", // Length
                "Tüpün dış çapını ölçün. Optik açıklığı ayrıca girin.", // Diameter
                "Kamera gövdesini en geniş yerinden ölçün.", // Camera
                "Zeminden plakanın üstüne veya sütunun dirseğine kadar ölçün.", // Height
                "Yuvarlak sütunda çapı, diğerlerinde karşılıklı yüzler arasındaki mesafeyi girin.", // Width
                "0 seçilirse taban genişliği otomatik hesaplanır.", // Base
                "Zeminden kubbenin dönüş halkasına kadar ölçün.", // Wall
                "Yarık kenarları arasındaki net genişliği ölçün.", // Slit
                "0° zenittir. Negatif değerler zenitten önce biter, pozitif değerler zeniti aşar.", // End
                "Sabit duvarları dış kenardan dış kenara ölçün.", // Outside
                "Bina merkezinden ölçün. Negatif değer yönü tersine çevirir.", // Away
                "Çatının duvarı aşan kısmı. Arka çıkıntı net açıklığı azaltır.", // Overhang
                "Kirişler hariç çatı kaplamasının kalınlığı.", // Thickness
                "0 seçilirse uzunluk çatının azami hareketine eşit olur.", // Track
                "Her çift iki rayı da destekler. 0 direkleri gizler.", // Posts
                "Yalnızca bu penceredeki benzetimi değiştirir. Cihazlar hareket etmez.", // Simulation
                "Ayarları değiştirmeden tüm modeli pencereye sığdırır.", // Reset
                "Her iki 3B görünümde de yakın tarafı gizler. %0 değerinde tamamı görünür. Kesit kamerayı izler.", // Fade
                "Kısa çizgiler 15°, orta çizgiler 45°, uzun çizgiler 90° gösterir.", // Ticks
                "Harfler duvarla birlikte solar ve gerekirse küçülür.", // Letters
                "Daha fazla alan için üst satırı gizleyin.", // Status
                "Bir renk seçin, kod girin veya renk örneğine tıklayın.", // Color
                "Renk tonu", // Hue
                "Doygunluk", // Saturation
                "Parlaklık", // Value
                "Otomatik", // Auto
                "Plakadan RA ve DEC eksenlerinin kesişimine kadar ölçün.", // Rise
                "Zeminden sabit duvarın üstüne kadar.", // RoofWall
                "Çatıyla birlikte hareket eden dikey bölümün yüksekliği.", // Side
                "Yatay düzlemle yaptığı açı. Düz çatı yatay kalır.", // Slope
                "Kiriş ve direklerin kesitini belirler.", // Beam
                "Duvardaki yazılardan bağımsız olarak zeminde kuzeyi gösterir.", // Compass
                "Net açıklık hareket mesafesinden çıkıntının çıkarılmasıyla bulunur ve bina uzunluğunu aşmaz.", // Opening
                "Tüpün ucundan kameranın arkasına kadar ölçün.", // Train
                "Hareket yönünü değiştirmeden mahyayı veya eğimi 90° döndürür.", // Turn
                "Tek eğimli çatının yüksek ve alçak taraflarını değiştirir.", // Reverse
                "Otomatik mod enlemin mutlak değerini kullanır. Kutup yüksekliğini elle girmek için kapatın.", // Polar
                "Dirsekten montaj flanşına kadar kutup ekseni boyunca ölçün.", // Arm
                "Bölümü açmak veya kapatmak için tıklayın. Profil oturum boyunca bölümleri ve kaydırma konumunu hatırlar.", // Section
            },
            ["ar"] = new[] {
                "يحدد التصميم البصري نموذج الأنبوب ثلاثي الأبعاد.", // Design
                "قس طول الأنبوب من دون مجموعة التصوير.", // Length
                "قس القطر الخارجي للأنبوب. أدخل الفتحة البصرية بشكل منفصل.", // Diameter
                "قس جسم الكاميرا عند أعرض نقطة.", // Camera
                "قس من الأرضية إلى أعلى اللوح أو إلى انحناء العمود.", // Height
                "أدخل القطر للعمود الدائري أو المسافة بين وجهين متقابلين للعمود المضلع.", // Width
                "عند 0 يُحسب عرض القاعدة تلقائيًا.", // Base
                "قس من الأرضية إلى حلقة دوران القبة.", // Wall
                "قس العرض الصافي بين حافتي الشق.", // Slit
                "تعني 0° سمت الرأس. تنتهي القيم السالبة قبله وتمتد الموجبة إلى ما بعده.", // End
                "قس الجدران الثابتة بين الحافتين الخارجيتين.", // Outside
                "قس من مركز المبنى. تعكس القيمة السالبة الاتجاه المحدد.", // Away
                "بروز السقف خارج الجدار. يقلل البروز الخلفي الفتحة الصافية.", // Overhang
                "سماكة غطاء السقف من دون العوارض.", // Thickness
                "عند 0 يساوي الطول أقصى مسافة لحركة السقف.", // Track
                "كل زوج يسند السكتين. يخفي 0 الدعامات.", // Posts
                "يغيّر المحاكاة في هذه النافذة فقط. لا تتحرك الأجهزة.", // Simulation
                "يعيد إظهار النموذج كاملًا مع الاحتفاظ بالإعدادات.", // Reset
                "يخفي الجانب القريب في كلا العرضين. عند 0٪ يظهر النموذج كاملًا. يتبع المقطع زاوية النظر.", // Fade
                "تدل الخطوط القصيرة على 15° والمتوسطة على 45° والطويلة على 90°.", // Ticks
                "تبهت الحروف مع الجدار وتصغر عند الحاجة.", // Letters
                "أخفِ السطر العلوي لتوفير مساحة أكبر.", // Status
                "اختر لونًا أو أدخل رمزه أو انقر على العينة.", // Color
                "درجة اللون", // Hue
                "التشبع", // Saturation
                "السطوع", // Value
                "تلقائي", // Auto
                "قس من اللوح إلى تقاطع محوري المطلع والميل.", // Rise
                "من الأرضية إلى أعلى الجدار الثابت.", // RoofWall
                "ارتفاع الجزء الرأسي المتحرك مع السقف.", // Side
                "زاوية الميل عن الأفقي. يبقى السقف المسطح أفقيًا.", // Slope
                "يحدد مقطع العوارض والدعامات.", // Beam
                "يعرض الشمال على الأرضية بشكل مستقل عن حروف الجدار.", // Compass
                "الفتحة الصافية تساوي مسافة الحركة ناقص البروز، بحد أقصى طول المبنى.", // Opening
                "قس من طرف الأنبوب إلى ظهر الكاميرا.", // Train
                "يدير القمة أو الميل 90° مع بقاء اتجاه الحركة ثابتًا.", // Turn
                "يبدّل الجانبين العالي والمنخفض للسقف أحادي الميل.", // Reverse
                "يستخدم الوضع التلقائي القيمة المطلقة لخط العرض. أوقفه لإدخال ارتفاع القطب يدويًا.", // Polar
                "قس من الانحناء إلى شفة الحامل على امتداد المحور القطبي.", // Arm
                "انقر لفتح القسم أو طيه. يتذكر الملف الشخصي حالة الأقسام وموضع التمرير طوال الجلسة.", // Section
            },
            ["he"] = new[] {
                "התכנון האופטי קובע את הדגם התלת־ממדי של הצינור.", // Design
                "יש למדוד את הצינור ללא מערך הצילום.", // Length
                "יש למדוד את הקוטר החיצוני של הצינור. המפתח האופטי מוגדר בנפרד.", // Diameter
                "יש למדוד את גוף המצלמה בנקודה הרחבה ביותר.", // Camera
                "יש למדוד מהרצפה עד החלק העליון של הלוח או עד כיפוף העמוד.", // Height
                "בעמוד עגול יש להזין קוטר, ובעמוד מצולע את המרחק בין פאות נגדיות.", // Width
                "בערך 0 רוחב הבסיס מחושב אוטומטית.", // Base
                "יש למדוד מהרצפה עד טבעת הסיבוב של הכיפה.", // Wall
                "יש למדוד את הרוחב הפנוי בין שולי החריץ.", // Slit
                "0° מציין את הזנית. ערך שלילי מסתיים לפניה וחיובי עובר אותה.", // End
                "יש למדוד את הקירות הקבועים בין הקצוות החיצוניים.", // Outside
                "יש למדוד ממרכז המבנה. ערך שלילי הופך את הכיוון.", // Away
                "בליטת הגג מעבר לקיר. הבליטה האחורית מקטינה את הפתח הפנוי.", // Overhang
                "עובי כיסוי הגג ללא הקורות.", // Thickness
                "בערך 0 האורך שווה למהלך המרבי של הגג.", // Track
                "כל זוג תומך בשתי המסילות. 0 מסתיר את העמודים.", // Posts
                "רק ההדמיה בחלון הזה משתנה. הציוד נשאר במקומו.", // Simulation
                "התאמת הדגם כולו לחלון תוך שמירה על ההגדרות.", // Reset
                "הסתרת הצד הקרוב בשתי התצוגות. בערך 0% הכול גלוי. החתך עוקב אחר זווית הצפייה.", // Fade
                "סימנים קצרים מציינים 15°, בינוניים 45° וארוכים 90°.", // Ticks
                "האותיות דוהות עם הקיר וקטנות לפי הצורך.", // Letters
                "הסתרת השורה העליונה מפנה מקום לדגם.", // Status
                "אפשר לבחור צבע, להזין קוד או ללחוץ על הדוגמית.", // Color
                "גוון", // Hue
                "רוויה", // Saturation
                "בהירות", // Value
                "אוטומטי", // Auto
                "מדידה מהלוח עד למפגש צירי RA ו־DEC.", // Rise
                "מהרצפה עד ראש הקיר הקבוע.", // RoofWall
                "גובה החלק האנכי שנע יחד עם הגג.", // Side
                "זווית ביחס לאופק. גג שטוח נשאר אופקי.", // Slope
                "קביעת חתך הקורות והעמודים.", // Beam
                "הצפון מוצג על הרצפה בנפרד מהכיתוב על הקיר.", // Compass
                "הפתח הפנוי שווה למהלך פחות הבליטה, עד אורך המבנה.", // Opening
                "מדידה מקצה הצינור עד גב המצלמה.", // Train
                "סיבוב הרכס או השיפוע ב־90° תוך שמירה על כיוון התנועה.", // Turn
                "החלפה בין הצד הגבוה לנמוך בגג חד־שיפועי.", // Reverse
                "המצב האוטומטי משתמש בערך המוחלט של קו הרוחב. יש לכבותו להזנת גובה הקוטב ידנית.", // Polar
                "מדידה מהכיפוף עד לאוגן התושבת לאורך ציר הקוטב.", // Arm
                "לחיצה פותחת או סוגרת את הסעיף. הפרופיל זוכר את מצב הסעיפים ומיקום הגלילה עד סוף ההפעלה.", // Section
            },
            ["hi"] = new[] {
                "ऑप्टिकल बनावट ट्यूब का 3D मॉडल तय करती है।", // Design
                "कैमरा और उससे जुड़े उपकरणों को छोड़कर ट्यूब मापें।", // Length
                "ट्यूब का बाहरी व्यास मापें। प्रकाशीय द्वारक अलग दर्ज करें।", // Diameter
                "कैमरे के आवरण का सबसे चौड़ा भाग मापें।", // Camera
                "फ़र्श से प्लेट की ऊपरी सतह या स्तंभ के मोड़ तक मापें।", // Height
                "गोल स्तंभ के लिए व्यास और अन्य स्तंभों के लिए विपरीत सतहों की दूरी डालें।", // Width
                "0 पर आधार की चौड़ाई अपने आप तय होती है।", // Base
                "फ़र्श से गुंबद के घूर्णन वलय तक मापें।", // Wall
                "झिरी के किनारों के बीच की खुली चौड़ाई मापें।", // Slit
                "0° शिरोबिंदु है। ऋणात्मक मान इससे पहले और धनात्मक मान इसके आगे तक जाते हैं।", // End
                "स्थिर दीवारों के बाहरी किनारों के बीच मापें।", // Outside
                "भवन के केंद्र से मापें। ऋणात्मक मान दिशा उलट देता है।", // Away
                "दीवार से बाहर निकला छत का भाग। पिछला उभार खुली जगह घटाता है।", // Overhang
                "बीम को छोड़कर छत की परत की मोटाई।", // Thickness
                "0 पर लंबाई छत की अधिकतम चाल के बराबर होती है।", // Track
                "हर जोड़ी दोनों पटरियों को सहारा देती है। 0 से खंभे छिपते हैं।", // Posts
                "केवल इस विंडो का सिमुलेशन बदलता है। उपकरण स्थिर रहते हैं।", // Simulation
                "सेटिंग बदले बिना पूरा मॉडल विंडो में दिखाएँ।", // Reset
                "दोनों 3D दृश्यों में पास वाला भाग छिपता है। 0% पर सब दिखता है। कटाव कैमरे के साथ घूमता है।", // Fade
                "छोटे निशान 15°, मध्यम 45° और लंबे 90° दिखाते हैं।", // Ticks
                "अक्षर दीवार के साथ फीके पड़ते हैं और ज़रूरत पर छोटे होते हैं।", // Letters
                "अधिक जगह के लिए ऊपर की पंक्ति छिपाएँ।", // Status
                "रंग चुनें, कोड डालें या नमूने पर क्लिक करें।", // Color
                "रंगत", // Hue
                "संतृप्ति", // Saturation
                "चमक", // Value
                "स्वचालित", // Auto
                "प्लेट से RA और DEC अक्षों के मिलन बिंदु तक मापें।", // Rise
                "फ़र्श से स्थिर दीवार के शीर्ष तक।", // RoofWall
                "छत के साथ चलने वाले ऊर्ध्वाधर भाग की ऊँचाई।", // Side
                "क्षैतिज तल से कोण। सपाट छत क्षैतिज रहती है।", // Slope
                "बीम और खंभों का अनुप्रस्थ आकार तय करता है।", // Beam
                "दीवार के अक्षरों से स्वतंत्र रूप से फ़र्श पर उत्तर दिखाता है।", // Compass
                "खुली जगह चाल में से उभार घटाकर मिलती है, अधिकतम भवन की लंबाई तक।", // Opening
                "ट्यूब के सिरे से कैमरे के पिछले भाग तक मापें।", // Train
                "गति की दिशा बदले बिना छत की धार या ढलान को 90° घुमाता है।", // Turn
                "एक ढलान वाली छत की ऊँची और नीची तरफ़ बदलता है।", // Reverse
                "स्वचालित मोड अक्षांश का निरपेक्ष मान लेता है। ध्रुव की ऊँचाई स्वयं दर्ज करने के लिए इसे बंद करें।", // Polar
                "ध्रुवीय अक्ष पर मोड़ से माउंट के फ़्लैंज तक मापें।", // Arm
                "अनुभाग खोलने या बंद करने के लिए क्लिक करें। प्रोफ़ाइल इस सत्र के दौरान अनुभागों और स्क्रॉल की स्थिति को याद रखती है।", // Section
            },
            ["id"] = new[] {
                "Desain optik menentukan model 3D tabung.", // Design
                "Ukur tabung tanpa rangkaian pencitraan.", // Length
                "Ukur diameter luar tabung. Masukkan bukaan optik secara terpisah.", // Diameter
                "Ukur bagian terlebar bodi kamera.", // Camera
                "Ukur dari lantai ke atas pelat atau ke tekukan tiang.", // Height
                "Untuk tiang bulat masukkan diameter, untuk lainnya jarak antara sisi berhadapan.", // Width
                "Pada 0 lebar alas dihitung otomatis.", // Base
                "Ukur dari lantai ke cincin putar kubah.", // Wall
                "Ukur lebar bebas di antara tepi celah.", // Slit
                "0° berarti zenit. Nilai negatif berhenti sebelumnya, nilai positif melampauinya.", // End
                "Ukur dinding tetap dari tepi luar ke tepi luar.", // Outside
                "Ukur dari pusat bangunan. Nilai negatif membalik arah.", // Away
                "Bagian atap yang menjorok keluar dinding. Tonjolan belakang mengurangi bukaan bebas.", // Overhang
                "Tebal penutup atap tanpa balok.", // Thickness
                "Pada 0 panjang mengikuti jarak gerak maksimum atap.", // Track
                "Setiap pasang menopang kedua rel. 0 menyembunyikan tiang.", // Posts
                "Hanya mengubah simulasi di jendela ini. Perangkat tidak bergerak.", // Simulation
                "Paskan seluruh model ke jendela tanpa mengubah pengaturan.", // Reset
                "Menyembunyikan sisi dekat pada kedua tampilan 3D. Pada 0% semua terlihat. Potongan mengikuti kamera.", // Fade
                "Garis pendek menandai 15°, sedang 45°, panjang 90°.", // Ticks
                "Huruf memudar bersama dinding dan mengecil bila perlu.", // Letters
                "Sembunyikan baris atas agar lebih lega.", // Status
                "Pilih warna, masukkan kode atau klik contoh warna.", // Color
                "Rona", // Hue
                "Saturasi", // Saturation
                "Kecerahan", // Value
                "Otomatis", // Auto
                "Ukur dari pelat ke perpotongan sumbu RA dan DEC.", // Rise
                "Dari lantai ke atas dinding tetap.", // RoofWall
                "Tinggi bagian vertikal yang ikut bergerak bersama atap.", // Side
                "Sudut terhadap bidang horizontal. Atap datar tetap horizontal.", // Slope
                "Mengatur penampang balok dan tiang.", // Beam
                "Menunjukkan utara di lantai terlepas dari tulisan dinding.", // Compass
                "Bukaan bebas ialah jarak gerak dikurangi tonjolan, hingga panjang bangunan.", // Opening
                "Ukur dari ujung tabung ke bagian belakang kamera.", // Train
                "Memutar bubungan atau kemiringan 90° tanpa mengubah arah gerak.", // Turn
                "Menukar sisi tinggi dan rendah atap satu arah.", // Reverse
                "Mode otomatis memakai nilai mutlak lintang lokasi. Matikan untuk memasukkan ketinggian kutub secara manual.", // Polar
                "Ukur dari tekukan ke flensa dudukan sepanjang sumbu kutub.", // Arm
                "Klik untuk membuka atau menutup bagian ini. Profil mengingat bagian dan posisi gulir selama sesi ini.", // Section
            },
            ["vi"] = new[] {
                "Thiết kế quang học quyết định mô hình 3D của ống kính.", // Design
                "Đo chiều dài ống, không tính cụm chụp ảnh.", // Length
                "Đo đường kính ngoài của ống. Nhập khẩu độ quang học riêng.", // Diameter
                "Đo phần rộng nhất của vỏ máy ảnh.", // Camera
                "Đo từ sàn đến mặt trên của tấm đế hoặc đến chỗ gấp của trụ.", // Height
                "Với trụ tròn hãy nhập đường kính, với trụ khác nhập khoảng cách giữa hai mặt đối diện.", // Width
                "Giá trị 0 tự động tính chiều rộng chân trụ.", // Base
                "Đo từ sàn đến vòng xoay mái vòm.", // Wall
                "Đo khoảng trống giữa hai mép khe.", // Slit
                "0° là thiên đỉnh. Giá trị âm dừng trước đó, giá trị dương vượt qua thiên đỉnh.", // End
                "Đo từ mép ngoài này đến mép ngoài kia của các tường cố định.", // Outside
                "Đo từ tâm tòa nhà. Giá trị âm đảo chiều đã chỉ định.", // Away
                "Phần mái nhô ra khỏi tường. Phần nhô phía sau làm giảm độ mở thông thoáng.", // Overhang
                "Độ dày tấm mái không tính dầm.", // Thickness
                "Ở 0, chiều dài bằng hành trình tối đa của mái.", // Track
                "Mỗi cặp đỡ cả hai ray. 0 ẩn các cột đỡ.", // Posts
                "Chỉ thay đổi mô phỏng trong cửa sổ này. Thiết bị không di chuyển.", // Simulation
                "Đưa toàn bộ mô hình vào khung mà vẫn giữ cài đặt.", // Reset
                "Ẩn mặt gần trong cả hai chế độ xem 3D. Ở 0% mọi phần đều hiện. Mặt cắt đi theo góc nhìn.", // Fade
                "Vạch ngắn chỉ 15°, vạch vừa 45°, vạch dài 90°.", // Ticks
                "Chữ mờ theo tường và thu nhỏ khi cần.", // Letters
                "Ẩn dòng trên cùng để có thêm chỗ.", // Status
                "Chọn màu, nhập mã hoặc bấm vào mẫu màu.", // Color
                "Sắc độ", // Hue
                "Độ bão hòa", // Saturation
                "Độ sáng", // Value
                "Tự động", // Auto
                "Đo từ tấm đế đến giao điểm của trục RA và DEC.", // Rise
                "Từ sàn đến đỉnh tường cố định.", // RoofWall
                "Chiều cao phần thẳng đứng di chuyển cùng mái.", // Side
                "Góc so với phương ngang. Mái bằng vẫn nằm ngang.", // Slope
                "Đặt tiết diện của dầm và cột.", // Beam
                "Chỉ hướng bắc trên sàn độc lập với chữ trên tường.", // Compass
                "Độ mở bằng hành trình trừ phần nhô, tối đa bằng chiều dài tòa nhà.", // Opening
                "Đo từ đầu ống đến mặt sau máy ảnh.", // Train
                "Xoay đỉnh hoặc độ dốc mái 90° mà vẫn giữ hướng di chuyển.", // Turn
                "Đổi bên cao và thấp của mái một dốc.", // Reverse
                "Chế độ tự động dùng giá trị tuyệt đối của vĩ độ. Tắt để nhập độ cao cực thủ công.", // Polar
                "Đo từ chỗ gấp đến mặt bích giá đỡ dọc theo trục cực.", // Arm
                "Nhấp để mở hoặc thu gọn mục này. Hồ sơ ghi nhớ trạng thái các mục và vị trí cuộn trong phiên này.", // Section
            },
            ["ja"] = new[] {
                "光学形式に応じて鏡筒の3Dモデルが変わります。", // Design
                "撮影機材を除いた鏡筒の前端から後端までを測ります。", // Length
                "鏡筒の外径を測ります。光学的な有効口径は別に入力します。", // Diameter
                "カメラ本体の最も幅の広い部分を測ります。", // Camera
                "床から取付板の上面まで、屈曲柱では曲がりまでを測ります。", // Height
                "丸柱は直径、多角柱は向かい合う面の間隔を入力します。", // Width
                "0では底部の幅を自動計算します。", // Base
                "床からドームの回転リングまでを測ります。", // Wall
                "スリット両端の間の有効幅を測ります。", // Slit
                "0°は天頂です。負の値は天頂の手前、正の値は天頂を越えた位置です。", // End
                "固定壁の外側から反対側の外側まで測ります。", // Outside
                "建物の中心が基準です。負の値で指定方向と逆に移動します。", // Away
                "壁から屋根が突き出す長さです。後ろの張り出し分だけ有効開口が狭まります。", // Overhang
                "梁を除いた屋根板の厚さです。", // Thickness
                "0では屋根の最大移動距離と同じ長さになります。", // Track
                "1組で両方のレールを支えます。0で支柱を非表示にします。", // Posts
                "このウィンドウのシミュレーションだけを変更します。機器は動きません。", // Simulation
                "設定を変えずにモデル全体をウィンドウに収めます。", // Reset
                "両方の3D表示で手前側を隠します。0%では全体を表示します。断面は視点に追従します。", // Fade
                "短い目盛りは15°、中は45°、長い目盛りは90°を示します。", // Ticks
                "文字は壁とともに薄くなり、必要に応じて縮小されます。", // Letters
                "上の行を隠すと表示領域が広がります。", // Status
                "色を選ぶか、コードを入力するか、色見本をクリックします。", // Color
                "色相", // Hue
                "彩度", // Saturation
                "明度", // Value
                "自動", // Auto
                "取付板から赤経軸と赤緯軸の交点までを測ります。", // Rise
                "床から固定壁の上端までです。", // RoofWall
                "屋根と一緒に動く垂直部分の高さです。", // Side
                "水平面からの角度です。陸屋根は水平のままです。", // Slope
                "梁と支柱の断面寸法を設定します。", // Beam
                "壁の文字とは独立して床に北を表示します。", // Compass
                "有効開口は移動距離から張り出しを引いた値で、建物の長さが上限です。", // Opening
                "鏡筒の端からカメラの背面までを測ります。", // Train
                "移動方向を変えずに棟または傾斜を90°回転します。", // Turn
                "片流れ屋根の高い側と低い側を入れ替えます。", // Reverse
                "自動では観測地の緯度の絶対値を使います。手動で極軸高度を入力するには解除します。", // Polar
                "曲がりから赤道儀の取付フランジまで極軸に沿って測ります。", // Arm
                "クリックして項目を開閉します。このセッション中はプロファイルごとに開閉状態とスクロール位置を記憶します。", // Section
            },
            ["ko"] = new[] {
                "광학 설계에 따라 경통의 3D 모델이 달라집니다.", // Design
                "촬영 장치를 제외하고 경통의 앞뒤 끝 사이를 측정합니다.", // Length
                "경통의 바깥지름을 측정합니다. 광학 구경은 따로 입력합니다.", // Diameter
                "카메라 본체의 가장 넓은 부분을 측정합니다.", // Camera
                "바닥부터 장착판 윗면까지, 꺾인 기둥은 굽은 곳까지 측정합니다.", // Height
                "원형 기둥은 지름을, 다른 기둥은 마주 보는 면 사이의 거리를 입력합니다.", // Width
                "0이면 받침대 너비를 자동으로 계산합니다.", // Base
                "바닥에서 돔의 회전 링까지 측정합니다.", // Wall
                "슬릿 양쪽 가장자리 사이의 유효 폭을 측정합니다.", // Slit
                "0°는 천정입니다. 음수는 천정 앞에서 끝나고 양수는 천정을 넘어갑니다.", // End
                "고정 벽의 바깥쪽 모서리 사이를 측정합니다.", // Outside
                "건물 중심을 기준으로 합니다. 음수는 표시된 방향의 반대입니다.", // Away
                "지붕이 벽 밖으로 나온 길이입니다. 뒤쪽 돌출부만큼 유효 개방 폭이 줄어듭니다.", // Overhang
                "보를 제외한 지붕판의 두께입니다.", // Thickness
                "0이면 지붕의 최대 이동 거리를 사용합니다.", // Track
                "한 쌍이 양쪽 레일을 받칩니다. 0이면 지지대를 숨깁니다.", // Posts
                "이 창의 시뮬레이션만 바뀝니다. 장치는 움직이지 않습니다.", // Simulation
                "설정을 유지하면서 모델 전체를 창에 맞춥니다.", // Reset
                "두 3D 보기에서 가까운 쪽을 숨깁니다. 0%에서는 전체가 보입니다. 단면은 시점을 따라갑니다.", // Fade
                "짧은 눈금은 15°, 중간은 45°, 긴 눈금은 90°를 나타냅니다.", // Ticks
                "글자는 벽과 함께 흐려지고 필요하면 작아집니다.", // Letters
                "위쪽 줄을 숨겨 공간을 확보합니다.", // Status
                "색상을 선택하거나 코드를 입력하거나 색상 견본을 클릭합니다.", // Color
                "색조", // Hue
                "채도", // Saturation
                "명도", // Value
                "자동", // Auto
                "장착판에서 적경축과 적위축의 교점까지 측정합니다.", // Rise
                "바닥에서 고정 벽 상단까지입니다.", // RoofWall
                "지붕과 함께 움직이는 수직 부분의 높이입니다.", // Side
                "수평면에 대한 각도입니다. 평지붕은 수평을 유지합니다.", // Slope
                "보와 지지대의 단면 크기를 설정합니다.", // Beam
                "벽의 글자와 별도로 바닥에 북쪽을 표시합니다.", // Compass
                "유효 개방 폭은 이동 거리에서 돌출 길이를 뺀 값이며 건물 길이를 넘지 않습니다.", // Opening
                "경통 끝에서 카메라 뒷면까지 측정합니다.", // Train
                "이동 방향은 유지하고 용마루나 경사를 90° 회전합니다.", // Turn
                "외쪽 지붕의 높은 쪽과 낮은 쪽을 바꿉니다.", // Reverse
                "자동 모드에서는 관측지 위도의 절댓값을 씁니다. 극축 고도를 직접 입력하려면 끄세요.", // Polar
                "꺾인 곳에서 마운트 플랜지까지 극축을 따라 측정합니다.", // Arm
                "클릭하여 이 섹션을 펼치거나 접습니다. 현재 세션 동안 프로필별로 섹션 상태와 스크롤 위치를 기억합니다.", // Section
            },
            ["zh-CN"] = new[] {
                "光学结构决定镜筒的三维模型。", // Design
                "测量镜筒前后两端的距离，不含拍摄组件。", // Length
                "测量镜筒外径，光学有效口径另行输入。", // Diameter
                "测量相机外壳最宽的部位。", // Camera
                "从地面量到安装板上表面。弯柱量到弯折处。", // Height
                "圆柱输入直径，多边形柱输入两个对面之间的距离。", // Width
                "设为 0 时自动计算底座宽度。", // Base
                "从地面量到圆顶旋转环。", // Wall
                "测量狭缝两侧边缘之间的净宽。", // Slit
                "0° 表示天顶。负值表示止于天顶之前，正值表示越过天顶。", // End
                "测量固定墙体外缘之间的距离。", // Outside
                "以建筑中心为原点，负值表示与所示方向相反。", // Away
                "屋顶伸出墙面的距离。后方挑檐会减小净开口。", // Overhang
                "屋面板厚度，不含横梁。", // Thickness
                "设为 0 时采用屋顶的最大行程。", // Track
                "每对支柱支撑两条导轨。设为 0 可隐藏支柱。", // Posts
                "仅改变此窗口中的模拟状态，不会移动设备。", // Simulation
                "让整个模型重新适应窗口，保留原有设置。", // Reset
                "在两个三维视图中隐藏靠近观察者的一侧。0% 时显示全部。剖面随视角移动。", // Fade
                "短刻度表示 15°，中刻度表示 45°，长刻度表示 90°。", // Ticks
                "文字随墙体淡化，空间不足时自动缩小。", // Letters
                "隐藏顶行，为模型留出更多空间。", // Status
                "选择预设颜色、输入色码或单击色块。", // Color
                "色相", // Hue
                "饱和度", // Saturation
                "明度", // Value
                "自动", // Auto
                "从安装板量到赤经轴与赤纬轴的交点。", // Rise
                "从地面量到固定墙顶。", // RoofWall
                "随屋顶移动的垂直部分的高度。", // Side
                "屋面与水平面的夹角。平屋顶始终水平。", // Slope
                "设置横梁和支柱的截面尺寸。", // Beam
                "在地面指示北方，不受墙面文字设置影响。", // Compass
                "净开口等于行程减去挑檐长度，最大为建筑长度。", // Opening
                "从镜筒末端量到相机背面。", // Train
                "将屋脊或坡向旋转 90°，移动方向不变。", // Turn
                "交换单坡屋顶的高低两侧。", // Reverse
                "自动模式使用观测地纬度的绝对值。关闭后可手动输入极轴高度角。", // Polar
                "沿极轴从弯折处量到赤道仪安装法兰。", // Arm
                "单击可展开或折叠此栏目。本次会话期间，每个配置文件分别记住栏目状态和滚动位置。", // Section
            },
            ["zh-TW"] = new[] {
                "光學結構決定鏡筒的 3D 模型。", // Design
                "量測鏡筒前後兩端的距離，不含攝影組件。", // Length
                "量測鏡筒外徑，光學有效口徑另行輸入。", // Diameter
                "量測相機外殼最寬的部位。", // Camera
                "從地面量到安裝板上表面。彎柱量到彎折處。", // Height
                "圓柱輸入直徑，多邊形柱輸入兩相對面之間的距離。", // Width
                "設為 0 時自動計算底座寬度。", // Base
                "從地面量到圓頂旋轉環。", // Wall
                "量測狹縫兩側邊緣之間的淨寬。", // Slit
                "0° 表示天頂。負值表示止於天頂之前，正值表示越過天頂。", // End
                "量測固定牆體外緣之間的距離。", // Outside
                "以建築中心為原點，負值表示與所示方向相反。", // Away
                "屋頂伸出牆面的距離。後方屋簷會縮小淨開口。", // Overhang
                "屋面板厚度，不含橫樑。", // Thickness
                "設為 0 時使用屋頂的最大行程。", // Track
                "每對支柱支撐兩條導軌。設為 0 可隱藏支柱。", // Posts
                "只改變此視窗中的模擬狀態，不會移動設備。", // Simulation
                "讓整個模型重新符合視窗大小，保留原有設定。", // Reset
                "在兩個 3D 檢視中隱藏靠近觀察者的一側。0% 時顯示全部。剖面隨視角移動。", // Fade
                "短刻度表示 15°，中刻度表示 45°，長刻度表示 90°。", // Ticks
                "文字隨牆體淡化，空間不足時自動縮小。", // Letters
                "隱藏頂端列，為模型保留更多空間。", // Status
                "選擇預設顏色、輸入色碼或按一下色塊。", // Color
                "色相", // Hue
                "飽和度", // Saturation
                "明度", // Value
                "自動", // Auto
                "從安裝板量到赤經軸與赤緯軸的交點。", // Rise
                "從地面量到固定牆頂。", // RoofWall
                "隨屋頂移動的垂直部分高度。", // Side
                "屋面與水平面的夾角。平屋頂始終水平。", // Slope
                "設定橫樑和支柱的截面尺寸。", // Beam
                "在地面指示北方，不受牆面文字設定影響。", // Compass
                "淨開口等於行程減去屋簷長度，最大為建築長度。", // Opening
                "從鏡筒末端量到相機背面。", // Train
                "將屋脊或坡向旋轉 90°，移動方向不變。", // Turn
                "交換單坡屋頂的高低兩側。", // Reverse
                "自動模式使用觀測地緯度的絕對值。關閉後可手動輸入極軸高度角。", // Polar
                "沿極軸從彎折處量到赤道儀安裝法蘭。", // Arm
                "按一下可展開或摺疊此區段。本次工作階段中，各設定檔會分別記住區段狀態和捲動位置。", // Section
            },
            ["zh-HK"] = new[] {
                "光學結構決定鏡筒的 3D 模型。", // Design
                "量度鏡筒前後兩端的距離，不包括拍攝組件。", // Length
                "量度鏡筒外徑，光學有效口徑另行輸入。", // Diameter
                "量度相機外殼最闊的部分。", // Camera
                "由地面量至安裝板上表面。彎柱量至屈曲處。", // Height
                "圓柱輸入直徑，多邊形柱輸入兩個相對面之間的距離。", // Width
                "設為 0 時自動計算底座闊度。", // Base
                "由地面量至圓頂旋轉環。", // Wall
                "量度狹縫兩側邊緣之間的淨闊度。", // Slit
                "0° 表示天頂。負值表示止於天頂之前，正值表示越過天頂。", // End
                "量度固定牆身外緣之間的距離。", // Outside
                "以建築物中心為原點，負值表示與所示方向相反。", // Away
                "屋頂伸出牆身的距離。後方屋簷會減少淨開口。", // Overhang
                "屋面板厚度，不包括橫樑。", // Thickness
                "設為 0 時使用屋頂的最大行程。", // Track
                "每對支柱支撐兩條導軌。設為 0 可隱藏支柱。", // Posts
                "只改變此視窗中的模擬狀態，不會移動設備。", // Simulation
                "將整個模型重新配合視窗大小，保留原有設定。", // Reset
                "在兩個 3D 檢視中隱藏靠近觀察者的一側。0% 時顯示全部。剖面隨視角移動。", // Fade
                "短刻度代表 15°，中刻度代表 45°，長刻度代表 90°。", // Ticks
                "文字隨牆身淡化，空間不足時自動縮小。", // Letters
                "隱藏頂行，為模型騰出更多空間。", // Status
                "選擇預設顏色、輸入色碼或按一下色辦。", // Color
                "色相", // Hue
                "飽和度", // Saturation
                "明度", // Value
                "自動", // Auto
                "由安裝板量至赤經軸與赤緯軸的交點。", // Rise
                "由地面量至固定牆頂。", // RoofWall
                "隨屋頂移動的垂直部分高度。", // Side
                "屋面與水平面的夾角。平屋頂保持水平。", // Slope
                "設定橫樑及支柱的截面尺寸。", // Beam
                "在地面指示北方，不受牆身文字設定影響。", // Compass
                "淨開口等於行程減去屋簷長度，最大為建築物長度。", // Opening
                "由鏡筒末端量至相機背面。", // Train
                "將屋脊或坡向旋轉 90°，移動方向不變。", // Turn
                "對調單坡屋頂的高低兩側。", // Reverse
                "自動模式採用觀測地緯度的絕對值。關閉後可手動輸入極軸高度角。", // Polar
                "沿極軸由屈曲處量至赤道儀安裝法蘭。", // Arm
                "按一下可展開或摺疊此部分。在本次工作階段中，各設定檔會分別記住開合狀態及捲動位置。", // Section
            },
        };

        internal static IEnumerable<string> Languages => words.Keys;

        private static string[] Notes(CultureInfo culture) {
            if (words.TryGetValue(culture.Name,out var row) ||
                words.TryGetValue(culture.TwoLetterISOLanguageName,out row)) return row;
            return words["en"];
        }
    }
}
