// Dome3D 0.0.3.7 – self-contained translations; language follows NINA profile.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using NINA.Core.Locale;
using NINA.Dome3D.Helpers;
using System.Windows.Media;

namespace NINA.Dome3D {
    public sealed class DomeStrings {
        private static readonly string[] Keys = { "ModelOptions", "OpticalDesign", "ModelColour", "Wall", "Slit", "BehindZenith", "TubeLength", "TubeDiameter", "Preview", "Symbolic", "ProfileHint", "OffsetHint", "OpacityHint", "TubeHint", "Safety", "Invalid", "Reflector", "Refractor", "Truss", "Red", "Blue", "Green", "Black", "White", "Yellow", "ShowStatus", "ShowCardinals", "ShowAzimuthTicks", "ShowGroundCompass", "ObservatoryColour", "Custom", "Gray", "WallLetterFont", "WallLetterHeight", "RigTitle", "PierHeight", "PierTop", "PierFoot", "MountRise", "CameraDiameter", "RigHint", "PierColour", "Markings", "ResetView", "Orientation" };
        private static readonly Dictionary<string,string[]> Words = new(StringComparer.OrdinalIgnoreCase) {
            { "en", new[] { "Model display", "Optical design", "Model colour", "Wall", "Slit", "Opening beyond zenith", "Tube length", "Tube diameter", "Preview", "symbolic", "Radius and mount offsets: active NINA profile.", "Orientation corrections in degrees; change only if the model points incorrectly.", "0% transparent, 100% opaque.", "Tube dimensions: 0 = original model.", "Preview only; not collision monitoring.", "Invalid or unavailable", "Reflector", "Refractor", "Truss", "Red", "Blue", "Green", "Black", "White", "Yellow", "Show status line", "Show compass letters on wall", "Show 15° azimuth scale", "Show compass rose on floor", "Observatory colour", "Custom", "Grey", "Wall lettering font", "Letter height", "Pier and mount", "Pier height", "Upper width", "Base width", "Plate to axis intersection", "Camera body diameter", "Set height or base width to 0 for automatic sizing. The camera scales independently of the tube. With a connected dome, the N.I.N.A. pivot stays fixed and the floor follows the pier foot.", "Pier colour", "Display and labels", "Reset view", "Orientation" } },
            { "de", new[] { "Modelldarstellung", "Optiktyp", "Modellfarbe", "Außenwand", "Kuppelspalt", "Öffnung hinter Zenit", "Tubuslänge", "Tubusdurchmesser", "Vorschau", "symbolisch", "Kuppelradius und Montierungsversätze: aktives NINA-Profil.", "Ausrichtungskorrekturen in Grad; nur bei falscher Modellrichtung ändern.", "0 % transparent, 100 % undurchsichtig.", "Tubusmaße: 0 = ursprüngliches Modell.", "Nur Vorschau; keine Kollisionsüberwachung.", "Ungültig oder nicht verfügbar", "Reflektor", "Refraktor", "Gitterrohr", "Rot", "Blau", "Grün", "Schwarz", "Weiß", "Gelb", "Statuszeile anzeigen", "Himmelsrichtungen an der Wand anzeigen", "15°-Azimutskala anzeigen", "Himmelsrose am Boden anzeigen", "Farbe der Sternwarte", "Benutzerdefiniert", "Grau", "Schriftart der Himmelsrichtungen", "Buchstabenhöhe", "Säule und Montierung", "Säulenhöhe", "Breite oben", "Breite am Fuß", "Montageplatte bis Achsenschnittpunkt", "Durchmesser Kameragehäuse", "Für automatische Maße bei Säulenhöhe oder Fußbreite 0 eintragen. Der Kameradurchmesser ist unabhängig vom Tubus. Bei verbundener Kuppel bleibt der N.I.N.A.-Drehpunkt fest. Der Boden folgt dem Säulenfuß.", "Säulenfarbe", "Anzeige und Beschriftung", "Ansicht zurücksetzen", "Ausrichtung" } },
            { "fr", new[] { "Affichage du modèle", "Type optique", "Couleur du modèle", "Paroi", "Fente", "Ouverture au-delà du zénith", "Longueur du tube", "Diamètre du tube", "Aperçu", "symbolique", "Rayon et décalages de monture : profil NINA actif.", "Corrections d’orientation en degrés ; uniquement si le modèle pointe mal.", "0 % transparent, 100 % opaque.", "Dimensions du tube : 0 = modèle d’origine.", "Aperçu uniquement ; pas de détection de collision.", "Non valide ou indisponible", "Réflecteur", "Réfracteur", "Treillis", "Rouge", "Bleu", "Vert", "Noir", "Blanc", "Jaune", "Afficher la ligne d’état", "Afficher les points cardinaux sur la paroi", "Afficher l’échelle d’azimut à 15°", "Afficher la rose des vents au sol", "Couleur de l’observatoire", "Personnalisée", "Gris", "Police des points cardinaux", "Hauteur des lettres", "Colonne et monture", "Hauteur de colonne", "Largeur en haut", "Largeur au sol", "Platine à l’intersection des axes", "Diamètre du boîtier de la caméra", "Saisir 0 pour calculer la hauteur ou la largeur au sol. La caméra est indépendante du tube. Avec une coupole connectée, le pivot N.I.N.A. reste fixe et le sol suit le pied.", "Couleur de la colonne", "Affichage et repères", "Réinitialiser la vue", "Orientation" } },
            { "it", new[] { "Visualizzazione modello", "Schema ottico", "Colore modello", "Parete", "Fessura", "Apertura oltre lo zenit", "Lunghezza tubo", "Diametro tubo", "Anteprima", "simbolico", "Raggio e offset montatura: profilo NINA attivo.", "Correzioni in gradi; modificare solo se il modello punta male.", "0% trasparente, 100% opaco.", "Dimensioni tubo: 0 = modello originale.", "Solo anteprima; nessun controllo collisioni.", "Non valido o non disponibile", "Riflettore", "Rifrattore", "Traliccio", "Rosso", "Blu", "Verde", "Nero", "Bianco", "Giallo", "Mostra riga di stato", "Mostra punti cardinali sulla parete", "Mostra scala azimutale a 15°", "Mostra la rosa dei venti sul pavimento", "Colore dell’osservatorio", "Personalizzato", "Grigio", "Carattere dei punti cardinali", "Altezza delle lettere", "Colonna e montatura", "Altezza colonna", "Larghezza superiore", "Larghezza alla base", "Piastra fino all’incrocio degli assi", "Diametro corpo camera", "Imposta a 0 l’altezza o la larghezza della base per il calcolo automatico. La camera è indipendente dal tubo. Con la cupola connessa il perno N.I.N.A. resta fisso e il pavimento segue la base.", "Colore della colonna", "Visualizzazione e indicatori", "Ripristina vista", "Orientamento" } },
            { "es", new[] { "Vista del modelo", "Diseño óptico", "Color del modelo", "Pared", "Ranura", "Apertura más allá del cénit", "Longitud del tubo", "Diámetro del tubo", "Vista previa", "simbólico", "Radio y desplazamientos de montura: perfil NINA activo.", "Correcciones de orientación en grados; cambiar solo si el modelo apunta mal.", "0 % transparente, 100 % opaco.", "Dimensiones del tubo: 0 = modelo original.", "Solo vista previa; no detecta colisiones.", "No válido o no disponible", "Reflector", "Refractor", "Celosía", "Rojo", "Azul", "Verde", "Negro", "Blanco", "Amarillo", "Mostrar línea de estado", "Mostrar puntos cardinales en la pared", "Mostrar escala de acimut cada 15°", "Mostrar la rosa de los vientos en el suelo", "Color del observatorio", "Personalizado", "Gris", "Fuente de los puntos cardinales", "Altura de las letras", "Columna y montura", "Altura de la columna", "Ancho superior", "Ancho de la base", "Placa hasta el cruce de ejes", "Diámetro del cuerpo de la cámara", "Usa 0 para calcular la altura o el ancho de la base. La cámara es independiente del tubo. Con la cúpula conectada el pivote de N.I.N.A. queda fijo y el suelo sigue la base.", "Color de la columna", "Vista y etiquetas", "Restablecer vista", "Orientación" } },
            { "gl", new[] { "Vista do modelo", "Deseño óptico", "Cor do modelo", "Parede", "Fenda", "Abertura alén do cénit", "Lonxitude do tubo", "Diámetro do tubo", "Vista previa", "simbólico", "Raio e desprazamentos da montura: perfil NINA activo.", "Correccións de orientación en graos; cambiar só se o modelo apunta mal.", "0 % transparente, 100 % opaco.", "Dimensións do tubo: 0 = modelo orixinal.", "Só vista previa; non detecta colisións.", "Non válido ou non dispoñible", "Reflector", "Refractor", "Estrutura aberta", "Vermello", "Azul", "Verde", "Negro", "Branco", "Amarelo", "Amosar liña de estado", "Amosar puntos cardinais na parede", "Amosar escala de acimut de 15°", "Amosar a rosa dos ventos no chan", "Cor do observatorio", "Personalizada", "Gris", "Tipo de letra dos puntos cardinais", "Altura das letras", "Columna e montura", "Altura da columna", "Ancho superior", "Ancho da base", "Placa ata o cruzamento dos eixes", "Diámetro da cámara", "Usa 0 para calcular a altura ou o ancho da base. A cámara é independente do tubo. Coa cúpula conectada o pivote de N.I.N.A. queda fixo e o chan segue a base.", "Cor da columna", "Vista e etiquetas", "Restablecer vista", "Orientación" } },
            { "ca", new[] { "Visualització del model", "Disseny òptic", "Color del model", "Paret", "Ranura", "Obertura més enllà del zenit", "Longitud del tub", "Diàmetre del tub", "Previsualització", "simbòlic", "Radi i desplaçaments de muntura: perfil NINA actiu.", "Correccions d’orientació en graus; canvieu-les només si el model apunta malament.", "0 % transparent, 100 % opac.", "Dimensions del tub: 0 = model original.", "Només previsualització; no detecta col·lisions.", "No vàlid o no disponible", "Reflector", "Refractor", "Gelosa", "Vermell", "Blau", "Verd", "Negre", "Blanc", "Groc", "Mostra la línia d’estat", "Mostra els punts cardinals a la paret", "Mostra l’escala d’azimut de 15°", "Mostra la rosa dels vents al terra", "Color de l’observatori", "Personalitzat", "Gris", "Tipus de lletra dels punts cardinals", "Alçada de les lletres", "Columna i muntura", "Alçada de la columna", "Amplada superior", "Amplada de la base", "Placa fins a la intersecció dels eixos", "Diàmetre del cos de la càmera", "Posa 0 per calcular l’alçada o l’amplada de la base. La càmera és independent del tub. Amb la cúpula connectada el pivot de N.I.N.A. es manté fix i el terra segueix la base.", "Color de la columna", "Vista i etiquetes", "Restableix la vista", "Orientació" } },
            { "eu", new[] { "Ereduaren bistaratzea", "Diseinu optikoa", "Ereduaren kolorea", "Horma", "Zirrikitua", "Zenitetik haragoko irekiera", "Hodiaren luzera", "Hodiaren diametroa", "Aurrebista", "sinbolikoa", "Erradioa eta munturaren desplazamenduak: NINAren profil aktiboa.", "Orientazio-zuzenketak gradutan; aldatu eredua gaizki zuzenduta badago soilik.", "% 0 gardena, % 100 opakua.", "Hodiaren neurriak: 0 = jatorrizko eredua.", "Aurrebista soilik; ez du talkarik detektatzen.", "Baliogabea edo ez dago erabilgarri", "Islatzailea", "Errefraktorea", "Sare-egitura", "Gorria", "Urdina", "Berdea", "Beltza", "Zuria", "Horia", "Erakutsi egoera-lerroa", "Erakutsi puntu kardinalak horman", "Erakutsi 15°-ko azimut-eskala", "Erakutsi haize-arrosa lurrean", "Behatokiaren kolorea", "Pertsonalizatua", "Grisa", "Puntu kardinalen letra-tipoa", "Letren altuera", "Zutabea eta muntura", "Zutabearen altuera", "Goiko zabalera", "Oinarriaren zabalera", "Plakatik ardatzen ebakidurara", "Kameraren diametroa", "Ezarri 0 altuera edo oinarriaren zabalera automatikoki kalkulatzeko. Kamera hodiaren independentea da. Kupula konektatuta, N.I.N.A. ardatza finko dago eta zoruak oinarriari jarraitzen dio.", "Zutabearen kolorea", "Bistaratzea eta etiketak", "Berrezarri ikuspegia", "Orientazioa" } },
            { "pt", new[] { "Visualização do modelo", "Tipo ótico", "Cor do modelo", "Parede", "Fenda", "Abertura para além do zénite", "Comprimento do tubo", "Diâmetro do tubo", "Pré-visualização", "simbólico", "Raio e deslocamentos da montagem: perfil NINA ativo.", "Correções de orientação em graus; alterar apenas se o modelo apontar incorretamente.", "0% transparente, 100% opaco.", "Dimensões do tubo: 0 = modelo original.", "Só pré-visualização; sem deteção de colisões.", "Inválido ou indisponível", "Refletor", "Refrator", "Treliça", "Vermelho", "Azul", "Verde", "Preto", "Branco", "Amarelo", "Mostrar linha de estado", "Mostrar pontos cardeais na parede", "Mostrar escala de azimute de 15°", "Mostrar a rosa dos ventos no chão", "Cor do observatório", "Personalizada", "Cinzento", "Tipo de letra dos pontos cardeais", "Altura das letras", "Coluna e montagem", "Altura da coluna", "Largura superior", "Largura da base", "Placa até à interseção dos eixos", "Diâmetro do corpo da câmara", "Use 0 para calcular a altura ou a largura da base. A câmara é independente do tubo. Com a cúpula ligada, o pivô de N.I.N.A. mantém-se fixo e o chão acompanha a base.", "Cor da coluna", "Vista e legendas", "Repor vista", "Orientação" } },
            { "pt-BR", new[] { "Visualização do modelo", "Tipo óptico", "Cor do modelo", "Parede", "Fenda", "Abertura além do zênite", "Comprimento do tubo", "Diâmetro do tubo", "Prévia", "simbólico", "Raio e deslocamentos da montagem: perfil NINA ativo.", "Correções de orientação em graus; altere apenas se o modelo apontar incorretamente.", "0% transparente, 100% opaco.", "Dimensões do tubo: 0 = modelo original.", "Apenas prévia; sem detecção de colisões.", "Inválido ou indisponível", "Refletor", "Refrator", "Treliça", "Vermelho", "Azul", "Verde", "Preto", "Branco", "Amarelo", "Mostrar linha de status", "Mostrar pontos cardeais na parede", "Mostrar escala de azimute de 15°", "Mostrar a rosa dos ventos no chão", "Cor do observatório", "Personalizada", "Cinza", "Fonte dos pontos cardeais", "Altura das letras", "Coluna e montagem", "Altura da coluna", "Largura superior", "Largura da base", "Placa até a interseção dos eixos", "Diâmetro do corpo da câmera", "Use 0 para calcular a altura ou a largura da base. A câmera é independente do tubo. Com a cúpula conectada, o pivô de N.I.N.A. fica fixo e o chão acompanha a base.", "Cor da coluna", "Exibição e rótulos", "Redefinir vista", "Orientação" } },
            { "nl", new[] { "Modelweergave", "Optisch ontwerp", "Modelkleur", "Wand", "Spleet", "Opening voorbij zenit", "Buislengte", "Buisdiameter", "Voorbeeld", "symbolisch", "Koepelstraal en monteringsoffsets: actief NINA-profiel.", "Oriëntatiecorrecties in graden; alleen aanpassen als het model verkeerd wijst.", "0% transparant, 100% ondoorzichtig.", "Buisafmetingen: 0 = oorspronkelijk model.", "Alleen voorbeeld; geen botsingsbewaking.", "Ongeldig of niet beschikbaar", "Reflector", "Refractor", "Vakwerk", "Rood", "Blauw", "Groen", "Zwart", "Wit", "Geel", "Statusregel weergeven", "Windrichtingen op de wand tonen", "Azimutschaal van 15° tonen", "Windroos op de vloer tonen", "Kleur van het observatorium", "Aangepast", "Grijs", "Lettertype van de windrichtingen", "Letterhoogte", "Zuil en montering", "Zuilhoogte", "Bovenbreedte", "Voetbreedte", "Plaat tot snijpunt van de assen", "Diameter camerabehuizing", "Vul 0 in voor automatische hoogte of voetbreedte. De camera schaalt onafhankelijk van de buis. Bij een verbonden koepel blijft het N.I.N.A.-draaipunt vast en volgt de vloer de voet.", "Kleur van de zuil", "Weergave en labels", "Weergave herstellen", "Oriëntatie" } },
            { "da", new[] { "Modelvisning", "Optisk design", "Modelfarve", "Væg", "Spalte", "Åbning forbi zenit", "Rørlængde", "Rørdiameter", "Forhåndsvisning", "symbolsk", "Radius og monteringsforskydninger: aktiv NINA-profil.", "Orienteringskorrektioner i grader; ændr kun hvis modellen peger forkert.", "0 % gennemsigtig, 100 % uigennemsigtig.", "Rørmål: 0 = oprindelig model.", "Kun forhåndsvisning; ingen kollisionsovervågning.", "Ugyldig eller utilgængelig", "Reflektor", "Refraktor", "Gitterrør", "Rød", "Blå", "Grøn", "Sort", "Hvid", "Gul", "Vis statuslinje", "Vis verdenshjørner på væggen", "Vis azimutskala med 15° intervaller", "Vis kompasrose på gulvet", "Observatoriets farve", "Brugerdefineret", "Grå", "Skrifttype til verdenshjørner", "Bogstavhøjde", "Søjle og montering", "Søjlehøjde", "Bredde øverst", "Fodbredde", "Plade til aksernes skæringspunkt", "Kamerahusets diameter", "Angiv 0 for automatisk højde eller fodbredde. Kameraet er uafhængigt af røret. Med tilsluttet kuppel er N.I.N.A.-drejepunktet fast, og gulvet følger foden.", "Søjlens farve", "Visning og mærker", "Nulstil visning", "Orientering" } },
            { "nb", new[] { "Modellvisning", "Optisk utforming", "Modellfarge", "Vegg", "Spalte", "Åpning forbi senit", "Rørlengde", "Rørdiameter", "Forhåndsvisning", "symbolsk", "Radius og monteringsforskyvninger: aktiv NINA-profil.", "Orienteringskorreksjoner i grader; endre bare hvis modellen peker feil.", "0 % gjennomsiktig, 100 % ugjennomsiktig.", "Rørmål: 0 = opprinnelig modell.", "Kun forhåndsvisning; ingen kollisjonsovervåking.", "Ugyldig eller utilgjengelig", "Reflektor", "Refraktor", "Fagverk", "Rød", "Blå", "Grønn", "Svart", "Hvit", "Gul", "Vis statuslinje", "Vis himmelretninger på veggen", "Vis azimutskala med 15° intervaller", "Vis kompassrose på gulvet", "Observatoriets farge", "Egendefinert", "Grå", "Skrifttype for himmelretninger", "Bokstavhøyde", "Søyle og montering", "Søylehøyde", "Bredde øverst", "Fotbredde", "Plate til aksenes krysningspunkt", "Diameter på kamerahuset", "Bruk 0 for automatisk høyde eller fotbredde. Kameraet er uavhengig av røret. Med tilkoblet kuppel er dreiepunktet i N.I.N.A. fast, og gulvet følger foten.", "Søylefarge", "Visning og merking", "Tilbakestill visning", "Retning" } },
            { "sv", new[] { "Modellvisning", "Optisk konstruktion", "Modellfärg", "Vägg", "Spalt", "Öppning förbi zenit", "Tublängd", "Tubdiameter", "Förhandsvisning", "symbolisk", "Radie och monteringsförskjutningar: aktiv NINA-profil.", "Orienteringskorrigeringar i grader; ändra endast om modellen pekar fel.", "0 % genomskinlig, 100 % ogenomskinlig.", "Tubmått: 0 = ursprunglig modell.", "Endast förhandsvisning; ingen kollisionsövervakning.", "Ogiltig eller otillgänglig", "Reflektor", "Refraktor", "Fackverk", "Röd", "Blå", "Grön", "Svart", "Vit", "Gul", "Visa statusrad", "Visa väderstreck på väggen", "Visa azimutskala med 15° intervall", "Visa kompassros på golvet", "Observatoriets färg", "Anpassad", "Grå", "Typsnitt för väderstrecken", "Bokstavshöjd", "Pelare och montering", "Pelarhöjd", "Bredd upptill", "Fotbredd", "Platta till axlarnas skärningspunkt", "Kamerahusets diameter", "Ange 0 för automatisk höjd eller fotbredd. Kameran är oberoende av tuben. Med ansluten kupol ligger vridpunkten i N.I.N.A. fast och golvet följer foten.", "Pelarfärg", "Visning och etiketter", "Återställ vy", "Orientering" } },
            { "fi", new[] { "Mallin näyttö", "Optinen rakenne", "Mallin väri", "Seinä", "Rako", "Aukko zeniitin yli", "Putken pituus", "Putken halkaisija", "Esikatselu", "symbolinen", "Säde ja jalustan siirtymät: aktiivinen NINA-profiili.", "Suuntakorjaukset asteina; muuta vain, jos malli osoittaa väärin.", "0 % läpinäkyvä, 100 % peittävä.", "Putken mitat: 0 = alkuperäinen malli.", "Vain esikatselu; ei törmäysvalvontaa.", "Virheellinen tai ei saatavilla", "Peilikaukoputki", "Linssikaukoputki", "Ristikkorakenne", "Punainen", "Sininen", "Vihreä", "Musta", "Valkoinen", "Keltainen", "Näytä tilarivi", "Näytä ilmansuunnat seinällä", "Näytä 15° atsimuuttiasteikko", "Näytä ilmansuuntaruusu lattialla", "Observatorion väri", "Mukautettu", "Harmaa", "Ilmansuuntien fontti", "Kirjainten korkeus", "Jalustapylväs ja jalusta", "Pylvään korkeus", "Yläleveys", "Jalan leveys", "Levystä akselien leikkauspisteeseen", "Kamerarungon halkaisija", "Aseta korkeudeksi tai jalan leveydeksi 0 automaattista laskentaa varten. Kamera ei skaalaudu putken mukana. Kun kupu on kytketty, N.I.N.A.-kiertopiste pysyy paikallaan ja lattia seuraa jalkaa.", "Pylvään väri", "Näkymä ja merkinnät", "Palauta näkymä", "Suuntaus" } },
            { "pl", new[] { "Wyświetlanie modelu", "Układ optyczny", "Kolor modelu", "Ściana", "Szczelina", "Otwarcie poza zenit", "Długość tuby", "Średnica tuby", "Podgląd", "symbolicznie", "Promień i przesunięcia montażu: aktywny profil NINA.", "Korekty orientacji w stopniach; zmieniaj tylko przy błędnym kierunku modelu.", "0% przezroczysty, 100% nieprzezroczysty.", "Wymiary tuby: 0 = model oryginalny.", "Tylko podgląd; bez monitorowania kolizji.", "Nieprawidłowe lub niedostępne", "Reflektor", "Refraktor", "Kratownica", "Czerwony", "Niebieski", "Zielony", "Czarny", "Biały", "Żółty", "Pokaż pasek stanu", "Pokaż kierunki świata na ścianie", "Pokaż skalę azymutu co 15°", "Pokaż różę wiatrów na podłodze", "Kolor obserwatorium", "Niestandardowy", "Szary", "Czcionka kierunków świata", "Wysokość liter", "Słup i montaż", "Wysokość słupa", "Szerokość u góry", "Szerokość podstawy", "Od płyty do przecięcia osi", "Średnica korpusu kamery", "Wpisz 0, aby obliczyć wysokość lub szerokość podstawy. Kamera skaluje się niezależnie od tuby. Po podłączeniu kopuły punkt obrotu N.I.N.A. jest stały, a podłoga podąża za podstawą.", "Kolor kolumny", "Widok i oznaczenia", "Przywróć widok", "Orientacja" } },
            { "cs", new[] { "Zobrazení modelu", "Optická konstrukce", "Barva modelu", "Stěna", "Štěrbina", "Otevření za zenitem", "Délka tubusu", "Průměr tubusu", "Náhled", "symbolicky", "Poloměr a posuny montáže: aktivní profil NINA.", "Korekce orientace ve stupních; měňte pouze při nesprávném směru modelu.", "0 % průhledné, 100 % neprůhledné.", "Rozměry tubusu: 0 = původní model.", "Pouze náhled; bez kontroly kolizí.", "Neplatné nebo nedostupné", "Reflektor", "Refraktor", "Příhradový tubus", "Červená", "Modrá", "Zelená", "Černá", "Bílá", "Žlutá", "Zobrazit stavový řádek", "Zobrazit světové strany na stěně", "Zobrazit azimutovou stupnici po 15°", "Zobrazit kompasovou růžici na podlaze", "Barva observatoře", "Vlastní", "Šedá", "Písmo světových stran", "Výška písmen", "Sloup a montáž", "Výška sloupu", "Horní šířka", "Šířka paty", "Od desky k průsečíku os", "Průměr těla kamery", "Pro výpočet výšky nebo šířky paty zadejte 0. Kamera se mění nezávisle na tubusu. S připojenou kopulí zůstává střed otáčení N.I.N.A. pevný a podlaha sleduje patu.", "Barva sloupu", "Zobrazení a popisky", "Obnovit pohled", "Orientace" } },
            { "sk", new[] { "Zobrazenie modelu", "Optická konštrukcia", "Farba modelu", "Stena", "Štrbina", "Otvorenie za zenitom", "Dĺžka tubusu", "Priemer tubusu", "Náhľad", "symbolicky", "Polomer a posuny montáže: aktívny profil NINA.", "Korekcie orientácie v stupňoch; meňte iba pri nesprávnom smere modelu.", "0 % priehľadné, 100 % nepriehľadné.", "Rozmery tubusu: 0 = pôvodný model.", "Len náhľad; bez kontroly kolízií.", "Neplatné alebo nedostupné", "Reflektor", "Refraktor", "Priehradový tubus", "Červená", "Modrá", "Zelená", "Čierna", "Biela", "Žltá", "Zobraziť stavový riadok", "Zobraziť svetové strany na stene", "Zobraziť azimutovú stupnicu po 15°", "Zobraziť kompasovú ružicu na podlahe", "Farba observatória", "Vlastná", "Sivá", "Písmo svetových strán", "Výška písmen", "Stĺp a montáž", "Výška stĺpa", "Horná šírka", "Šírka základne", "Od dosky po priesečník osí", "Priemer tela kamery", "Pre výpočet výšky alebo šírky základne zadajte 0. Kamera je nezávislá od tubusu. S pripojenou kupolou zostáva stred otáčania N.I.N.A. pevný a podlaha sleduje základňu.", "Farba stĺpa", "Zobrazenie a popisy", "Obnoviť pohľad", "Orientácia" } },
            { "hr", new[] { "Prikaz modela", "Optički dizajn", "Boja modela", "Zid", "Prorez", "Otvor iza zenita", "Duljina cijevi", "Promjer cijevi", "Pregled", "simbolički", "Polumjer i pomaci montaže: aktivni NINA profil.", "Korekcije orijentacije u stupnjevima; mijenjajte samo ako model pokazuje pogrešno.", "0 % prozirno, 100 % neprozirno.", "Dimenzije cijevi: 0 = izvorni model.", "Samo pregled; bez nadzora sudara.", "Neispravno ili nedostupno", "Reflektor", "Refraktor", "Rešetka", "Crvena", "Plava", "Zelena", "Crna", "Bijela", "Žuta", "Prikaži redak stanja", "Prikaži strane svijeta na zidu", "Prikaži ljestvicu azimuta svakih 15°", "Prikaži ružu vjetrova na podu", "Boja zvjezdarnice", "Prilagođeno", "Siva", "Font strana svijeta", "Visina slova", "Stup i montaža", "Visina stupa", "Gornja širina", "Širina postolja", "Od ploče do sjecišta osi", "Promjer kućišta kamere", "Za automatsku visinu ili širinu postolja upišite 0. Kamera je neovisna o tubusu. Kad je kupola spojena, točka okretanja u N.I.N.A. ostaje fiksna, a pod prati postolje.", "Boja stupa", "Prikaz i oznake", "Vrati prikaz", "Orijentacija" } },
            { "hu", new[] { "Modell megjelenítése", "Optikai rendszer", "Modell színe", "Fal", "Rés", "Nyílás a zeniten túl", "Tubus hossza", "Tubus átmérője", "Előnézet", "jelképes", "Sugár és mechanikaeltolások: aktív NINA-profil.", "Iránykorrekciók fokban; csak hibás modellirány esetén módosítsa.", "0% átlátszó, 100% átlátszatlan.", "Tubusméretek: 0 = eredeti modell.", "Csak előnézet; nincs ütközésfigyelés.", "Érvénytelen vagy nem elérhető", "Reflektor", "Refraktor", "Rácsos tubus", "Piros", "Kék", "Zöld", "Fekete", "Fehér", "Sárga", "Állapotsor megjelenítése", "Égtájak megjelenítése a falon", "15°-os azimutskála megjelenítése", "Szélrózsa megjelenítése a padlón", "Az obszervatórium színe", "Egyéni", "Szürke", "Égtájak betűtípusa", "Betűmagasság", "Oszlop és mechanika", "Oszlopmagasság", "Felső szélesség", "Talpszélesség", "A lemeztől a tengelyek metszéspontjáig", "Kameraház átmérője", "Automatikus magassághoz vagy talpszélességhez írjon be 0-t. A kamera a tubustól független. Csatlakoztatott kupolánál a N.I.N.A. forgáspontja rögzített, a padló a talpat követi.", "Oszlop színe", "Nézet és feliratok", "Nézet visszaállítása", "Tájolás" } },
            { "ro", new[] { "Afișare model", "Tip optic", "Culoare model", "Perete", "Fantă", "Deschidere dincolo de zenit", "Lungime tub", "Diametru tub", "Previzualizare", "simbolic", "Raza și deplasările monturii: profil NINA activ.", "Corecții de orientare în grade; modificați doar dacă modelul indică greșit.", "0% transparent, 100% opac.", "Dimensiuni tub: 0 = model original.", "Doar previzualizare; fără monitorizarea coliziunilor.", "Nevalid sau indisponibil", "Reflector", "Refractor", "Zăbrele", "Roșu", "Albastru", "Verde", "Negru", "Alb", "Galben", "Afișează linia de stare", "Afișează punctele cardinale pe perete", "Afișează scala azimutului din 15° în 15°", "Afișează roza vânturilor pe podea", "Culoarea observatorului", "Personalizat", "Gri", "Fontul punctelor cardinale", "Înălțimea literelor", "Coloană și montură", "Înălțimea coloanei", "Lățime sus", "Lățimea bazei", "De la placă la intersecția axelor", "Diametrul corpului camerei", "Introduceți 0 pentru calculul înălțimii sau lățimii bazei. Camera este independentă de tub. Când cupola este conectată, pivotul N.I.N.A. rămâne fix, iar podeaua urmează baza.", "Culoarea coloanei", "Afișare și etichete", "Resetează vizualizarea", "Orientare" } },
            { "bg", new[] { "Изглед на модела", "Оптична схема", "Цвят на модела", "Стена", "Процеп", "Отвор след зенита", "Дължина на тръбата", "Диаметър на тръбата", "Преглед", "символично", "Радиус и отмествания на монтировката: активен профил NINA.", "Корекции на ориентацията в градуси; променяйте само при грешна посока на модела.", "0% прозрачно, 100% непрозрачно.", "Размери на тръбата: 0 = оригинален модел.", "Само преглед; без контрол за сблъсък.", "Невалидно или недостъпно", "Рефлектор", "Рефрактор", "Решетъчна конструкция", "Червен", "Син", "Зелен", "Черен", "Бял", "Жълт", "Показване на реда за състояние", "Показване на посоките върху стената", "Показване на азимутна скала през 15°", "Показване на розата на ветровете на пода", "Цвят на обсерваторията", "По избор", "Сиво", "Шрифт на посоките", "Височина на буквите", "Колона и монтировка", "Височина на колоната", "Горна ширина", "Ширина на основата", "От плочата до пресечната точка на осите", "Диаметър на камерата", "Задайте 0 за автоматична височина или ширина на основата. Камерата е независима от тръбата. При свързан купол центърът на въртене на N.I.N.A. остава фиксиран, а подът следва основата.", "Цвят на колоната", "Изглед и надписи", "Нулиране на изгледа", "Ориентация" } },
            { "ru", new[] { "Отображение модели", "Оптическая схема", "Цвет модели", "Стена", "Щель", "Открытие за зенитом", "Длина трубы", "Диаметр трубы", "Предпросмотр", "условно", "Радиус и смещения монтировки: активный профиль NINA.", "Коррекции ориентации в градусах; изменяйте только при неверном направлении модели.", "0% прозрачно, 100% непрозрачно.", "Размеры трубы: 0 = исходная модель.", "Только предпросмотр; без контроля столкновений.", "Недопустимо или недоступно", "Рефлектор", "Рефрактор", "Ферма", "Красный", "Синий", "Зелёный", "Чёрный", "Белый", "Жёлтый", "Показать строку состояния", "Показать стороны света на стене", "Показать шкалу азимута с шагом 15°", "Показывать розу ветров на полу", "Цвет обсерватории", "Пользовательский", "Серый", "Шрифт сторон света", "Высота букв", "Колонна и монтировка", "Высота колонны", "Ширина сверху", "Ширина основания", "От плиты до пересечения осей", "Диаметр корпуса камеры", "Для автоматического расчёта высоты или ширины основания введите 0. Размер камеры не зависит от трубы. При подключённом куполе центр вращения N.I.N.A. остаётся на месте, пол следует за основанием.", "Цвет колонны", "Вид и обозначения", "Сбросить вид", "Ориентация" } },
            { "uk", new[] { "Відображення моделі", "Оптична схема", "Колір моделі", "Стіна", "Щілина", "Відкриття за зенітом", "Довжина труби", "Діаметр труби", "Попередній перегляд", "умовно", "Радіус і зміщення монтування: активний профіль NINA.", "Корекції орієнтації в градусах; змінюйте лише за неправильного напрямку моделі.", "0% прозоро, 100% непрозоро.", "Розміри труби: 0 = початкова модель.", "Лише перегляд; без контролю зіткнень.", "Недійсно або недоступно", "Рефлектор", "Рефрактор", "Ферма", "Червоний", "Синій", "Зелений", "Чорний", "Білий", "Жовтий", "Показувати рядок стану", "Показувати сторони світу на стіні", "Показувати шкалу азимута з кроком 15°", "Показувати розу вітрів на підлозі", "Колір обсерваторії", "Власний", "Сірий", "Шрифт сторін світу", "Висота літер", "Колона і монтування", "Висота колони", "Ширина вгорі", "Ширина основи", "Від плити до перетину осей", "Діаметр корпуса камери", "Введіть 0 для розрахунку висоти або ширини основи. Розмір камери не залежить від труби. За підключеного купола центр обертання N.I.N.A. зафіксовано, а підлога рухається разом з основою.", "Колір колони", "Вигляд і позначки", "Скинути вигляд", "Орієнтація" } },
            { "el", new[] { "Εμφάνιση μοντέλου", "Οπτικός σχεδιασμός", "Χρώμα μοντέλου", "Τοίχωμα", "Σχισμή", "Άνοιγμα πέρα από το ζενίθ", "Μήκος σωλήνα", "Διάμετρος σωλήνα", "Προεπισκόπηση", "συμβολικό", "Ακτίνα και μετατοπίσεις στήριξης: ενεργό προφίλ NINA.", "Διορθώσεις προσανατολισμού σε μοίρες· αλλάξτε μόνο αν το μοντέλο δείχνει λάθος.", "0% διαφανές, 100% αδιαφανές.", "Διαστάσεις σωλήνα: 0 = αρχικό μοντέλο.", "Μόνο προεπισκόπηση· χωρίς έλεγχο συγκρούσεων.", "Μη έγκυρο ή μη διαθέσιμο", "Κατοπτρικό", "Διοπτρικό", "Δικτύωμα", "Κόκκινο", "Μπλε", "Πράσινο", "Μαύρο", "Λευκό", "Κίτρινο", "Εμφάνιση γραμμής κατάστασης", "Εμφάνιση σημείων του ορίζοντα στον τοίχο", "Εμφάνιση κλίμακας αζιμουθίου ανά 15°", "Εμφάνιση ανεμολογίου στο δάπεδο", "Χρώμα αστεροσκοπείου", "Προσαρμοσμένο", "Γκρι", "Γραμματοσειρά σημείων ορίζοντα", "Ύψος γραμμάτων", "Κολόνα και στήριξη", "Ύψος κολόνας", "Άνω πλάτος", "Πλάτος βάσης", "Από την πλάκα μέχρι την τομή των αξόνων", "Διάμετρος σώματος κάμερας", "Ορίστε 0 για αυτόματο ύψος ή πλάτος βάσης. Η κάμερα είναι ανεξάρτητη από τον σωλήνα. Με συνδεδεμένο θόλο το σημείο περιστροφής του N.I.N.A. μένει σταθερό και το δάπεδο ακολουθεί τη βάση.", "Χρώμα κολόνας", "Προβολή και ετικέτες", "Επαναφορά προβολής", "Προσανατολισμός" } },
            { "tr", new[] { "Model görünümü", "Optik tasarım", "Model rengi", "Duvar", "Yarık", "Zenit ötesi açıklık", "Tüp uzunluğu", "Tüp çapı", "Önizleme", "sembolik", "Yarıçap ve kundak ofsetleri: etkin NINA profili.", "Derece cinsinden yön düzeltmeleri; yalnızca model yanlış yöneliyorsa değiştirin.", "%0 saydam, %100 opak.", "Tüp ölçüleri: 0 = özgün model.", "Yalnızca önizleme; çarpışma denetimi yok.", "Geçersiz veya kullanılamıyor", "Reflektör", "Refraktör", "Kafes", "Kırmızı", "Mavi", "Yeşil", "Siyah", "Beyaz", "Sarı", "Durum satırını göster", "Duvarda ana yönleri göster", "15° azimut ölçeğini göster", "Zemin pusula gülünü göster", "Gözlemevi rengi", "Özel", "Gri", "Ana yönlerin yazı tipi", "Harf yüksekliği", "Kolon ve kundak", "Kolon yüksekliği", "Üst genişlik", "Taban genişliği", "Plakadan eksenlerin kesişimine", "Kamera gövdesi çapı", "Otomatik yükseklik veya taban genişliği için 0 girin. Kamera tüpten bağımsızdır. Kubbe bağlıyken N.I.N.A. dönme noktası sabit kalır ve zemin tabanı izler.", "Sütun rengi", "Görünüm ve etiketler", "Görünümü sıfırla", "Yönelim" } },
            { "ar", new[] { "عرض النموذج", "التصميم البصري", "لون النموذج", "الجدار", "الشق", "الفتحة بعد سمت الرأس", "طول الأنبوب", "قطر الأنبوب", "معاينة", "رمزي", "نصف القطر وإزاحات الحامل: ملف NINA النشط.", "تصحيحات الاتجاه بالدرجات؛ غيّرها فقط إذا كان اتجاه النموذج خاطئًا.", "0٪ شفاف، 100٪ معتم.", "أبعاد الأنبوب: 0 = النموذج الأصلي.", "معاينة فقط؛ لا تراقب التصادمات.", "غير صالح أو غير متاح", "عاكس", "كاسر", "هيكل شبكي", "أحمر", "أزرق", "أخضر", "أسود", "أبيض", "أصفر", "إظهار سطر الحالة", "إظهار الاتجاهات الرئيسية على الجدار", "إظهار مقياس السمت بفواصل 15°", "إظهار وردة الاتجاهات على الأرضية", "لون المرصد", "مخصص", "رمادي", "خط حروف الاتجاهات", "ارتفاع الحروف", "العمود والحامل", "ارتفاع العمود", "العرض العلوي", "عرض القاعدة", "من اللوح إلى تقاطع المحورين", "قطر جسم الكاميرا", "أدخل 0 لحساب الارتفاع أو عرض القاعدة تلقائيًا. حجم الكاميرا مستقل عن الأنبوب. عند اتصال القبة تبقى نقطة دوران N.I.N.A. ثابتة وتتبع الأرضية قاعدة العمود.", "لون العمود", "العرض والتسميات", "إعادة ضبط العرض", "الاتجاه" } },
            { "he", new[] { "תצוגת דגם", "תכנון אופטי", "צבע הדגם", "קיר", "חריץ", "פתיחה מעבר לזנית", "אורך הצינור", "קוטר הצינור", "תצוגה מקדימה", "סמלי", "רדיוס והיסטי החצובה: פרופיל NINA הפעיל.", "תיקוני כיוון במעלות; שנה רק אם הדגם מכוון באופן שגוי.", "0% שקוף, 100% אטום.", "מידות הצינור: 0 = הדגם המקורי.", "תצוגה בלבד; ללא ניטור התנגשויות.", "לא תקין או לא זמין", "מחזיר אור", "שובר אור", "מסבך", "אדום", "כחול", "ירוק", "שחור", "לבן", "צהוב", "הצגת שורת מצב", "הצגת רוחות השמיים על הקיר", "הצגת סולם אזימוט במרווחים של 15°", "הצגת שושנת הרוחות על הרצפה", "צבע המצפה", "מותאם אישית", "אפור", "גופן כיווני השמיים", "גובה האותיות", "עמוד וחצובה", "גובה העמוד", "רוחב עליון", "רוחב הבסיס", "מהלוח עד למפגש הצירים", "קוטר גוף המצלמה", "יש להזין 0 לחישוב אוטומטי של הגובה או רוחב הבסיס. גודל המצלמה אינו תלוי בצינור. כשהכיפה מחוברת נקודת הסיבוב של N.I.N.A. קבועה והרצפה עוקבת אחרי הבסיס.", "צבע העמוד", "תצוגה ותוויות", "איפוס תצוגה", "כיוון" } },
            { "hi", new[] { "मॉडल प्रदर्शन", "प्रकाशीय बनावट", "मॉडल का रंग", "दीवार", "स्लिट", "शीर्षबिंदु से आगे का खुलाव", "ट्यूब की लंबाई", "ट्यूब का व्यास", "पूर्वावलोकन", "प्रतीकात्मक", "त्रिज्या और माउंट ऑफ़सेट: सक्रिय NINA प्रोफ़ाइल।", "दिशा सुधार डिग्री में; मॉडल गलत दिशा दिखाए तभी बदलें।", "0% पारदर्शी, 100% अपारदर्शी।", "ट्यूब के माप: 0 = मूल मॉडल।", "केवल पूर्वावलोकन; टक्कर की निगरानी नहीं।", "अमान्य या अनुपलब्ध", "परावर्तक", "अपवर्तक", "ट्रस", "लाल", "नीला", "हरा", "काला", "सफ़ेद", "पीला", "स्थिति पंक्ति दिखाएँ", "दीवार पर मुख्य दिशाएँ दिखाएँ", "15° अज़ीमुथ पैमाना दिखाएँ", "फ़र्श पर दिशा चक्र दिखाएँ", "वेधशाला का रंग", "कस्टम", "धूसर", "दिशा अक्षरों का फ़ॉन्ट", "अक्षरों की ऊँचाई", "स्तंभ और माउंट", "स्तंभ की ऊँचाई", "ऊपरी चौड़ाई", "आधार की चौड़ाई", "प्लेट से अक्षों के मिलन बिंदु तक", "कैमरा बॉडी का व्यास", "ऊँचाई या आधार की चौड़ाई की स्वतः गणना के लिए 0 डालें। कैमरे का आकार ट्यूब से स्वतंत्र है। गुंबद जुड़ने पर N.I.N.A. का धुरी बिंदु स्थिर रहता है और फ़र्श आधार के साथ बदलता है।", "स्तंभ का रंग", "प्रदर्शन और लेबल", "दृश्य रीसेट करें", "दिशा" } },
            { "id", new[] { "Tampilan model", "Desain optik", "Warna model", "Dinding", "Celah", "Bukaan melewati zenit", "Panjang tabung", "Diameter tabung", "Pratinjau", "simbolis", "Radius dan offset dudukan: profil NINA aktif.", "Koreksi orientasi dalam derajat; ubah hanya jika arah model salah.", "0% transparan, 100% buram.", "Dimensi tabung: 0 = model asli.", "Hanya pratinjau; tanpa pemantauan tabrakan.", "Tidak valid atau tidak tersedia", "Reflektor", "Refraktor", "Rangka", "Merah", "Biru", "Hijau", "Hitam", "Putih", "Kuning", "Tampilkan baris status", "Tampilkan arah mata angin di dinding", "Tampilkan skala azimut setiap 15°", "Tampilkan mawar angin di lantai", "Warna observatorium", "Kustom", "Abu-abu", "Font arah mata angin", "Tinggi huruf", "Pilar dan dudukan", "Tinggi pilar", "Lebar atas", "Lebar alas", "Pelat ke perpotongan sumbu", "Diameter bodi kamera", "Isi 0 untuk menghitung tinggi atau lebar alas secara otomatis. Ukuran kamera tidak mengikuti tabung. Saat kubah terhubung, titik putar N.I.N.A. tetap dan lantai mengikuti alas.", "Warna pilar", "Tampilan dan label", "Atur ulang tampilan", "Orientasi" } },
            { "vi", new[] { "Hiển thị mô hình", "Thiết kế quang học", "Màu mô hình", "Tường", "Khe", "Độ mở qua thiên đỉnh", "Chiều dài ống", "Đường kính ống", "Xem trước", "tượng trưng", "Bán kính và độ lệch chân đế: hồ sơ NINA đang hoạt động.", "Hiệu chỉnh hướng theo độ; chỉ đổi khi mô hình chỉ sai hướng.", "0% trong suốt, 100% không trong suốt.", "Kích thước ống: 0 = mô hình gốc.", "Chỉ xem trước; không giám sát va chạm.", "Không hợp lệ hoặc không khả dụng", "Phản xạ", "Khúc xạ", "Giàn", "Đỏ", "Xanh lam", "Xanh lục", "Đen", "Trắng", "Vàng", "Hiển thị dòng trạng thái", "Hiển thị các hướng chính trên tường", "Hiển thị thang phương vị mỗi 15°", "Hiển thị hoa gió trên sàn", "Màu đài quan sát", "Tùy chỉnh", "Xám", "Phông chữ chỉ hướng", "Chiều cao chữ", "Trụ và giá đỡ", "Chiều cao trụ", "Chiều rộng đỉnh", "Chiều rộng chân", "Từ đĩa đến giao điểm hai trục", "Đường kính thân máy ảnh", "Nhập 0 để tự tính chiều cao hoặc chiều rộng chân trụ. Máy ảnh độc lập với ống. Khi kết nối mái vòm, tâm quay N.I.N.A. cố định và mặt sàn đi theo chân trụ.", "Màu trụ", "Hiển thị và nhãn", "Đặt lại góc nhìn", "Hướng" } },
            { "ja", new[] { "モデル表示", "光学方式", "モデルの色", "壁", "スリット", "天頂を越える開口", "鏡筒の長さ", "鏡筒の直径", "プレビュー", "模式表示", "半径と架台オフセット：使用中のNINAプロファイル。", "向きの補正（度）：モデルの向きが正しくない場合のみ変更。", "0%は透明、100%は不透明。", "鏡筒寸法：0は元のモデル。", "プレビューのみ。衝突監視ではありません。", "無効または取得不可", "反射式", "屈折式", "トラス", "赤", "青", "緑", "黒", "白", "黄", "ステータス行を表示", "壁に方位文字を表示", "15°刻みの方位目盛りを表示", "床の方位盤を表示", "観測所の色", "カスタム", "灰色", "方位文字のフォント", "文字の高さ", "ピラーと架台", "ピラーの高さ", "上部の幅", "底部の幅", "取付板から軸の交点まで", "カメラ本体の直径", "高さまたは底部の幅を自動計算するには 0 を入力します。カメラは鏡筒と別に拡縮します。ドーム接続時は N.I.N.A. の回転中心を固定し、床面をピラーの底に合わせます。", "ピラーの色", "表示とラベル", "表示をリセット", "向き" } },
            { "ko", new[] { "모델 표시", "광학 설계", "모델 색상", "벽", "슬릿", "천정 너머 개방", "경통 길이", "경통 지름", "미리 보기", "상징적 표시", "반지름과 마운트 오프셋: 활성 NINA 프로필.", "방향 보정(도): 모델 방향이 잘못된 경우에만 변경하세요.", "0% 투명, 100% 불투명.", "경통 치수: 0 = 원래 모델.", "미리 보기 전용이며 충돌 감시 기능은 아닙니다.", "유효하지 않거나 사용할 수 없음", "반사식", "굴절식", "트러스", "빨강", "파랑", "초록", "검정", "흰색", "노랑", "상태 줄 표시", "벽에 방위 문자 표시", "15° 간격의 방위각 눈금 표시", "바닥 방위표 표시", "천문대 색상", "사용자 지정", "회색", "방위 문자 글꼴", "문자 높이", "피어 및 마운트", "피어 높이", "상단 너비", "하단 너비", "플레이트에서 두 축의 교차점까지", "카메라 본체 지름", "높이 또는 하단 너비를 자동 계산하려면 0을 입력하세요. 카메라 크기는 경통과 별개입니다. 돔 연결 시 N.I.N.A. 회전 중심은 고정되고 바닥은 피어 하단에 맞춰집니다.", "기둥 색상", "표시 및 레이블", "보기 초기화", "방향" } },
            { "zh-CN", new[] { "模型显示", "光学设计", "模型颜色", "墙体", "狭缝", "越过天顶的开口", "镜筒长度", "镜筒直径", "预览", "示意", "半径和赤道仪偏移：当前 NINA 配置文件。", "方向修正（度）；仅在模型指向错误时更改。", "0% 透明，100% 不透明。", "镜筒尺寸：0 = 原始模型。", "仅用于预览，不监测碰撞。", "无效或不可用", "反射式", "折射式", "桁架", "红色", "蓝色", "绿色", "黑色", "白色", "黄色", "显示状态栏", "在墙壁上显示方位字母", "显示15°方位角刻度", "显示地面罗盘", "天文台颜色", "自定义", "灰色", "方位文字字体", "文字高度", "立柱与赤道仪", "立柱高度", "顶部宽度", "底部宽度", "安装板到轴线交点", "相机机身直径", "高度或底部宽度设为 0 时自动计算。相机尺寸独立于镜筒。连接圆顶后，N.I.N.A. 旋转中心保持不变，地面随柱底调整。", "立柱颜色", "显示和标签", "重置视图", "方向" } },
            { "zh-TW", new[] { "模型顯示", "光學設計", "模型顏色", "牆體", "狹縫", "越過天頂的開口", "鏡筒長度", "鏡筒直徑", "預覽", "示意", "半徑和赤道儀偏移：目前 NINA 設定檔。", "方向修正（度）；僅在模型指向錯誤時變更。", "0% 透明，100% 不透明。", "鏡筒尺寸：0 = 原始模型。", "僅供預覽，不監控碰撞。", "無效或無法取得", "反射式", "折射式", "桁架", "紅色", "藍色", "綠色", "黑色", "白色", "黃色", "顯示狀態列", "在牆壁上顯示方位字母", "顯示15°方位角刻度", "顯示地面羅盤", "天文台顏色", "自訂", "灰色", "方位文字字型", "文字高度", "立柱與赤道儀", "立柱高度", "頂部寬度", "底部寬度", "安裝板至軸線交點", "相機機身直徑", "高度或底部寬度設為 0 時自動計算。相機尺寸獨立於鏡筒。連接圓頂後，N.I.N.A. 旋轉中心保持不變，地面隨柱底調整。", "立柱顏色", "顯示和標籤", "重設檢視", "方向" } },
            { "zh-HK", new[] { "模型顯示", "光學設計", "模型顏色", "牆體", "狹縫", "越過天頂的開口", "鏡筒長度", "鏡筒直徑", "預覽", "示意", "半徑和赤道儀偏移：目前 NINA 設定檔。", "方向修正（度）；僅在模型指向錯誤時變更。", "0% 透明，100% 不透明。", "鏡筒尺寸：0 = 原始模型。", "僅供預覽，不監控碰撞。", "無效或無法取得", "反射式", "折射式", "桁架", "紅色", "藍色", "綠色", "黑色", "白色", "黃色", "顯示狀態列", "在牆壁上顯示方位字母", "顯示15°方位角刻度", "顯示地面羅盤", "天文台顏色", "自訂", "灰色", "方位文字字型", "文字高度", "立柱與赤道儀", "立柱高度", "頂部闊度", "底部闊度", "安裝板至軸線交點", "相機機身直徑", "高度或底部闊度設為 0 時自動計算。相機尺寸獨立於鏡筒。連接圓頂後，N.I.N.A. 旋轉中心保持不變，地面隨柱底調整。", "立柱顏色", "顯示和標籤", "重設檢視", "方向" } },
        };
        private readonly string[] _words;
        public CultureInfo Culture { get; }
        public System.Windows.Markup.XmlLanguage InputLanguage =>
            System.Windows.Markup.XmlLanguage.GetLanguage(Culture.IetfLanguageTag);
        public DomeStrings(CultureInfo culture) {
            Culture = culture ?? CultureInfo.GetCultureInfo("en-GB");
            if (!Words.TryGetValue(Culture.Name, out var words) &&
                !Words.TryGetValue(Culture.TwoLetterISOLanguageName, out words))
                words = Words["en"];
            _words = words;
        }

        public string this[string key] {
            get {
                if (key=="RigHint") return Culture.TwoLetterISOLanguageName=="de" ? "Säule und Kuppel stehen auf dem Boden. Nur bei Säulenhöhe 0 gilt der vertikale Profilversatz. Die Polhöhe folgt dem Standortbreitengrad oder einem manuellen Wert von 0 bis 90 Grad." : "The pier and dome share a fixed floor. Only a pier height of 0 uses the vertical profile offset. Polar altitude follows the site latitude or a manual value from 0 to 90 degrees.";
                int i = Array.IndexOf(Keys,key);
                if (i >= 0) return _words[i];
                return key switch {
                    "PolarAltitude" => Culture.TwoLetterISOLanguageName == "de" ? "Polhöhe" : "Polar altitude",
                    "PolarAuto" => Culture.TwoLetterISOLanguageName == "de" ? "Automatisch (N.I.N.A.-Standortbreitengrad)" : "Automatic (N.I.N.A. site latitude)",
                    "PolarManual" => Culture.TwoLetterISOLanguageName == "de" ? "Manuelle Polhöhe" : "Manual polar altitude",
                    "RoundPier" => Culture.TwoLetterISOLanguageName == "de" ? "Runde Säule" : "Round pier",
                    "BentPier" => Culture.TwoLetterISOLanguageName == "de" ? "Knicksäule" : "Bent pier",
                    "PierArm" => Culture.TwoLetterISOLanguageName == "de" ? "Armlänge" : "Arm length",
                    "PierArmWidth" => Culture.TwoLetterISOLanguageName == "de" ? "Armbreite an der Montierung" : "Arm width at mount",
                    "PivotHeight" => Culture.TwoLetterISOLanguageName == "de" ? "Höhe Achsenschnittpunkt" : "Axis intersection height",
                    "SideBySide" => Culture.TwoLetterISOLanguageName == "de" ? "Zwei Teleskope nebeneinander" : "Side-by-side telescopes",
                    "MainOffset" => Culture.TwoLetterISOLanguageName == "de" ? "Hauptteleskop ab DEC-Achse" : "Main telescope from DEC axis",
                    "SecondOffset" => Culture.TwoLetterISOLanguageName == "de" ? "Zweites Teleskop ab DEC-Achse" : "Second telescope from DEC axis",
                    "SwapSides" => Culture.TwoLetterISOLanguageName == "de" ? "Seiten tauschen" : "Swap sides",
                    "TubeGap" => Culture.TwoLetterISOLanguageName == "de" ? "Abstand zwischen den Tuben" : "Gap between tubes",
                    "SecondTube" => Culture.TwoLetterISOLanguageName == "de" ? "Zweites Teleskop" : "Second telescope",
                    "SideHint" => Culture.TwoLetterISOLanguageName == "de" ? "Das Hauptteleskop steht links, das zweite rechts, von den Kameras aus gesehen mit der Platte unten. Beide Abstände zählen von der DEC-Achse bis zur Tubusmitte und ersetzen den seitlichen Versatz des N.I.N.A.-Profils in der Darstellung." : "The main telescope is on the left and the second on the right, seen from the cameras with the plate below. Both distances run from the DEC axis to the tube centre. They replace the lateral offset of the N.I.N.A. profile in the display.",
                    "TubeShift" => Culture.TwoLetterISOLanguageName == "de" ? "Verschiebung auf dem Sattel (+ = vorn)" : "Shift on saddle (+ = forward)",
                    "TrainLength" => Culture.TwoLetterISOLanguageName == "de" ? "Länge Kamerastrang (Okularauszug bis Kamera)" : "Image train length (focuser to camera)",
                    "Piggyback" => Culture.TwoLetterISOLanguageName == "de" ? "Huckepack-Teleskop" : "Piggyback telescope",
                    "PiggyOnSecond" => Culture.TwoLetterISOLanguageName == "de" ? "Auf dem zweiten Teleskop" : "On the second telescope",
                    "PiggyHint" => Culture.TwoLetterISOLanguageName == "de" ? "Sitzt oben auf dem Hauptteleskop oder, bei zwei Teleskopen nebeneinander, wahlweise auf dem zweiten. Die Verschiebung zählt ab dem tragenden Teleskop. Bei einem Newton nach hinten schieben, damit es dessen Kamera nicht berührt." : "Sits on top of the main telescope or, in a side-by-side setup, optionally on the second one. The shift is relative to the telescope below. On a Newtonian, shift it back to clear the camera.",
                    "PiggyColour" => this["Piggyback"] + " – " + this["ModelColour"],
                    "SecondColour" => this["SecondTube"] + " – " + this["ModelColour"],
                    "RollOffRoof" => Culture.TwoLetterISOLanguageName == "de" ? "Rolldach" : "Roll-off roof",
                    "RoofLength" => Culture.TwoLetterISOLanguageName == "de" ? "Gebäudelänge (in Rollrichtung)" : "Building length (roll direction)",
                    "RoofWidth" => Culture.TwoLetterISOLanguageName == "de" ? "Gebäudebreite" : "Building width",
                    "RoofWall" => Culture.TwoLetterISOLanguageName == "de" ? "Wandhöhe" : "Wall height",
                    "RoofAzimuth" => Culture.TwoLetterISOLanguageName == "de" ? "Rollrichtung (Azimut)" : "Roll direction (azimuth)",
                    "RoofTravel" => Culture.TwoLetterISOLanguageName == "de" ? "Maximale Öffnung (Verfahrweg)" : "Maximum opening (travel)",
                    "RoofShape" => Culture.TwoLetterISOLanguageName == "de" ? "Dachform" : "Roof type",
                    "RoofGable" => Culture.TwoLetterISOLanguageName == "de" ? "Satteldach (Giebel)" : "Gable",
                    "RoofPent" => Culture.TwoLetterISOLanguageName == "de" ? "Pultdach (geneigt)" : "Tilted",
                    "RoofFlat" => Culture.TwoLetterISOLanguageName == "de" ? "Flachdach" : "Flat",
                    "RoofColour" => Culture.TwoLetterISOLanguageName == "de" ? "Dachfarbe" : "Roof colour",
                    "RoofPitch" => Culture.TwoLetterISOLanguageName == "de" ? "Dachneigung" : "Roof pitch",
                    "RoofSide" => Culture.TwoLetterISOLanguageName == "de" ? "Seitenhöhe am Dach" : "Side height below the eaves",
                    "RoofOverhang" => Culture.TwoLetterISOLanguageName == "de" ? "Dachüberstand" : "Roof overhang",
                    "RoofThickness" => Culture.TwoLetterISOLanguageName == "de" ? "Dachdicke" : "Roof thickness",
                    "RoofTurned" => Culture.TwoLetterISOLanguageName == "de" ? "First bzw. Neigung um 90° drehen" : "Turn ridge or slope by 90°",
                    "RoofReversed" => Culture.TwoLetterISOLanguageName == "de" ? "Hohe Seite tauschen (Pultdach)" : "Swap high side (tilted roof)",
                    "RoofTrack" => Culture.TwoLetterISOLanguageName == "de" ? "Schienen und Ausleger" : "Track and outriggers",
                    "RoofTrackLength" => Culture.TwoLetterISOLanguageName == "de" ? "Länge Ausleger (0 = automatisch)" : "Outrigger length (0 = automatic)",
                    "RoofPosts" => Culture.TwoLetterISOLanguageName == "de" ? "Stützenpaare" : "Pairs of posts",
                    "RoofBeam" => Culture.TwoLetterISOLanguageName == "de" ? "Breite Balken und Stützen" : "Beam and post width",
                    "ClearOpening" => Culture.TwoLetterISOLanguageName == "de" ? "Freie Öffnung" : "Clear opening",
                    "RoofHint" => Culture.TwoLetterISOLanguageName == "de" ? "Die Gebäudemitte liegt im Zentrum des Kompasses. Die horizontalen Versätze im N.I.N.A.-Profil verschieben das Teleskop. Azimut 0 rollt nach Norden, 90 nach Osten. Die Seitenhöhe ist der senkrechte Teil, der mit dem Dach fährt. Wandfarbe und Deckkraft stehen im Bereich Kuppel, die Deckkraft der Kuppel gilt auch für das Dach." : "The building is centred on the compass. The horizontal offsets of the N.I.N.A. profile move the telescope. Azimuth 0 rolls to the north, 90 to the east. The side height is the vertical part that moves with the roof. Wall colour and opacity are in the dome section, and the dome opacity also applies to the roof.",
                    "PickColor" => DomeManual.PickerTooltip(Culture),
                    "Geometry" => Loc.Instance["LblDomeMountGeometry"],
                    "Dome" => Loc.Instance["LblDome"],
                    "Radius" => Loc.Instance["LblDomeRadius"],
                    "Shutter" => Loc.Instance["LblDomeShutter"],
                    "Gem" => Loc.Instance["LblDomeGemAxisLength"],
                    "Mount" => Loc.Instance["LblMount"],
                    "Height" => Loc.Instance["LblHeight"],
                    "Width" => Loc.Instance["LblWidth"],
                    "Opacity" => Loc.Instance["LblOpacity"],
                    "Offset" => Loc.Instance["LblOffset"],
                    "Default" => Loc.Instance["LblDefault"],
                    "Open" => Loc.Instance["LblOpen"],
                    "Closed" => Loc.Instance["LblClosed"],
                    "Opening" => Loc.Instance["LblOpening"],
                    "Closing" => Loc.Instance["LblClosing"],
                    "Error" => Loc.Instance["LblError"],
                    "Unknown" => Loc.Instance["LblFlatDeviceUnknown"],
                    "Azimuth" => Loc.Instance["LblDomeAzimuth"],
                    "GeometryTitle" => "Dome3D – " + this["Geometry"],
                    "WallHeight" => this["Wall"] + " – " + this["Height"],
                    "SlitWidth" => this["Slit"] + " – " + this["Width"],
                    "WallOpacity" => this["Wall"] + " – " + this["Opacity"],
                    "DomeOpacity" => this["Dome"] + " – " + this["Opacity"],
                    "ShutterOpacity" => this["Shutter"] + " – " + this["Opacity"],
                    "XOffset" => this["Offset"] + " X (DEC)",
                    "YOffset" => this["Offset"] + " Y (RA)",
                    "ZOffset" => this["Offset"] + " Z",
                    "RC Truss" => "RC – " + this["Truss"],
                    _ => key
                };
            }
        }
        internal string ClearOpening(double mm,double percent) =>
            this["ClearOpening"] + " " + mm.ToString("0",Culture) + " mm (" + percent.ToString("0",Culture) + " %)";
        public string InvalidField(string key) => this["Invalid"] + ": " + this[key];
    }

    // Stable choice objects preserve selected colour/OTA values on language changes.
    public sealed class DomeChoice<T> : INotifyPropertyChanged {
        private readonly Func<string> _label;
        public T Value { get; }
        public string Label => _label();
        internal DomeChoice(T value, Func<string> label) { Value=value; _label=label; }
        public event PropertyChangedEventHandler PropertyChanged;
        internal void Refresh() => PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(Label)));
    }

    public partial class Dome3DPlugin {
        public DomeStrings DomeText => new DomeStrings(_profileService.ActiveProfile?.ApplicationSettings?.Language);
        private DomeChoice<string>[] _tubeChoices, _observatoryChoices, _pierChoices, _roofChoices;
        private DomeChoice<Model3DType>[] _domeStyles;
        private DomeChoice<RoofType>[] _roofForms;
        private const string CustomColorKey = "Custom";

        // Keep original preset colours (including locally added Takahashi yellow).
        private static Dictionary<string, Color> Palette(Color? defaultColor) {
            var colours = new Dictionary<string, Color>(StringComparer.Ordinal);
            if (defaultColor.HasValue) colours.Add("Default", defaultColor.Value);
            foreach (var item in ModelColors) colours[item.Key] = item.Value;
            colours.TryAdd("Gray", Color.FromRgb(128,128,128));
            colours.TryAdd("Yellow", Color.FromRgb(255,255,0));
            return colours;
        }

        private DomeChoice<string>[] ColorChoices(Color? defaultColor) =>
            Palette(defaultColor).Keys.Append(CustomColorKey)
                .Select(key => new DomeChoice<string>(key, () => DomeText[key])).ToArray();

        public DomeChoice<string>[] TubeColorChoices => _tubeChoices ??= ColorChoices(null);
        public DomeChoice<string>[] ObservatoryColorChoices => _observatoryChoices ??= ColorChoices(DomePreviewOptions.DefaultObservatoryColor);

        public DomeChoice<string>[] PierColorChoices => _pierChoices ??= ColorChoices(DomePreviewOptions.DefaultPierColor);

        public DomeChoice<string>[] RoofColorChoices => _roofChoices ??= ColorChoices(DomePreviewOptions.DefaultRoofColor);

        private static string FormatColor(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";

        private Color ParseHexColor(string value) {
            string hex = (value ?? "").Trim();
            if (hex.StartsWith("#", StringComparison.Ordinal)) hex = hex.Substring(1);
            if (hex.Length != 6 || !uint.TryParse(hex, NumberStyles.AllowHexSpecifier,
                    CultureInfo.InvariantCulture, out uint rgb))
                throw new ArgumentException(DomeText["Invalid"] + ": #RRGGBB");
            return Color.FromRgb((byte)(rgb >> 16), (byte)((rgb >> 8) & 255), (byte)(rgb & 255));
        }

        private static string PresetFor(Color color, Color? defaultColor) {
            foreach (var item in Palette(defaultColor))
                if (FormatColor(item.Value) == FormatColor(color)) return item.Key;
            return CustomColorKey;
        }

        public string DomeTubeColorPreset {
            get => PresetFor(ModelColor, null);
            set {
                if (value != null && Palette(null).TryGetValue(value, out var c))
                    ModelColor = c;
            }
        }
        public string DomeTubeHex {
            get => FormatColor(ModelColor);
            set => ModelColor = ParseHexColor(value);
        }
        public Brush DomeTubeBrush => new SolidColorBrush(Color.FromRgb(ModelColor.R, ModelColor.G, ModelColor.B));

        private void NotifyModelColorChanged() {
            RaisePropertyChanged(nameof(ModelColor));
            RaisePropertyChanged(nameof(DomeTubeHex));
            RaisePropertyChanged(nameof(DomeTubeColorPreset));
            RaisePropertyChanged(nameof(DomeTubeBrush));
        }

        public Color DomeOta2Color {
            get => _pluginOptions.GetValueColor(DomePreviewOptions.DomeOta2Color, DomePreviewOptions.DefaultSecondColor);
            set {
                _pluginOptions.SetValueColor(DomePreviewOptions.DomeOta2Color, Color.FromRgb(value.R,value.G,value.B));
                NotifySecondColorChanged();
            }
        }
        public string DomeOta2ColorPreset {
            get => PresetFor(DomeOta2Color, null);
            set {
                if (value != null && Palette(null).TryGetValue(value, out var c))
                    DomeOta2Color = c;
            }
        }
        public string DomeOta2Hex {
            get => FormatColor(DomeOta2Color);
            set => DomeOta2Color = ParseHexColor(value);
        }
        public Brush DomeOta2Brush => new SolidColorBrush(DomeOta2Color);

        private void NotifySecondColorChanged() {
            RaisePropertyChanged(nameof(DomeOta2Color));
            RaisePropertyChanged(nameof(DomeOta2Hex));
            RaisePropertyChanged(nameof(DomeOta2ColorPreset));
            RaisePropertyChanged(nameof(DomeOta2Brush));
        }

        public Color DomePiggyColor {
            get => _pluginOptions.GetValueColor(DomePreviewOptions.DomePiggyColor, DomePreviewOptions.DefaultSecondColor);
            set {
                _pluginOptions.SetValueColor(DomePreviewOptions.DomePiggyColor, Color.FromRgb(value.R,value.G,value.B));
                NotifyPiggyColorChanged();
            }
        }
        public string DomePiggyColorPreset {
            get => PresetFor(DomePiggyColor, null);
            set {
                if (value != null && Palette(null).TryGetValue(value, out var c))
                    DomePiggyColor = c;
            }
        }
        public string DomePiggyHex {
            get => FormatColor(DomePiggyColor);
            set => DomePiggyColor = ParseHexColor(value);
        }
        public Brush DomePiggyBrush => new SolidColorBrush(DomePiggyColor);

        private void NotifyPiggyColorChanged() {
            RaisePropertyChanged(nameof(DomePiggyColor));
            RaisePropertyChanged(nameof(DomePiggyHex));
            RaisePropertyChanged(nameof(DomePiggyColorPreset));
            RaisePropertyChanged(nameof(DomePiggyBrush));
        }

        public Color DomeRoofColor {
            get => _pluginOptions.GetValueColor(DomePreviewOptions.DomeRoofColor, DomePreviewOptions.DefaultRoofColor);
            set {
                _pluginOptions.SetValueColor(DomePreviewOptions.DomeRoofColor, Color.FromRgb(value.R,value.G,value.B));
                NotifyRoofColorChanged();
            }
        }
        public string DomeRoofColorPreset {
            get => PresetFor(DomeRoofColor, DomePreviewOptions.DefaultRoofColor);
            set {
                if (value != null && Palette(DomePreviewOptions.DefaultRoofColor).TryGetValue(value, out var c))
                    DomeRoofColor = c;
            }
        }
        public string DomeRoofHex {
            get => FormatColor(DomeRoofColor);
            set => DomeRoofColor = ParseHexColor(value);
        }
        public Brush DomeRoofBrush => new SolidColorBrush(DomeRoofColor);

        private void NotifyRoofColorChanged() {
            RaisePropertyChanged(nameof(DomeRoofColor));
            RaisePropertyChanged(nameof(DomeRoofHex));
            RaisePropertyChanged(nameof(DomeRoofColorPreset));
            RaisePropertyChanged(nameof(DomeRoofBrush));
        }

        public Color DomeObservatoryColor {
            get => _pluginOptions.GetValueColor(DomePreviewOptions.DomeObservatoryColor,
                DomePreviewOptions.DefaultObservatoryColor);
            set {
                _pluginOptions.SetValueColor(DomePreviewOptions.DomeObservatoryColor,
                    Color.FromRgb(value.R,value.G,value.B));
                NotifyObservatoryColorChanged();
            }
        }
        public string DomeObservatoryPreset {
            get => PresetFor(DomeObservatoryColor, DomePreviewOptions.DefaultObservatoryColor);
            set {
                if (value != null && Palette(DomePreviewOptions.DefaultObservatoryColor).TryGetValue(value, out var c))
                    DomeObservatoryColor = c;
            }
        }
        public string DomeObservatoryHex {
            get => FormatColor(DomeObservatoryColor);
            set => DomeObservatoryColor = ParseHexColor(value);
        }
        public Brush DomeObservatoryBrush => new SolidColorBrush(Color.FromRgb(
            DomeObservatoryColor.R, DomeObservatoryColor.G, DomeObservatoryColor.B));

        private void NotifyObservatoryColorChanged() {
            RaisePropertyChanged(nameof(DomeObservatoryColor));
            RaisePropertyChanged(nameof(DomeObservatoryHex));
            RaisePropertyChanged(nameof(DomeObservatoryPreset));
            RaisePropertyChanged(nameof(DomeObservatoryBrush));
        }
        public Color DomePierColor {
            get => _pluginOptions.GetValueColor(DomePreviewOptions.DomePierColor, DomePreviewOptions.DefaultPierColor);
            set {
                _pluginOptions.SetValueColor(DomePreviewOptions.DomePierColor, Color.FromRgb(value.R,value.G,value.B));
                NotifyPierColorChanged();
            }
        }
        public string DomePierPreset {
            get => PresetFor(DomePierColor, DomePreviewOptions.DefaultPierColor);
            set {
                if (value != null && Palette(DomePreviewOptions.DefaultPierColor).TryGetValue(value, out var c))
                    DomePierColor = c;
            }
        }
        public string DomePierHex {
            get => FormatColor(DomePierColor);
            set => DomePierColor = ParseHexColor(value);
        }
        public Brush DomePierBrush => new SolidColorBrush(DomePierColor);

        private void NotifyPierColorChanged() {
            RaisePropertyChanged(nameof(DomePierColor));
            RaisePropertyChanged(nameof(DomePierHex));
            RaisePropertyChanged(nameof(DomePierPreset));
            RaisePropertyChanged(nameof(DomePierBrush));
        }

        public DomeChoice<Model3DType>[] DomeStyles => _domeStyles ??=
            OTAStyles.Select(p => new DomeChoice<Model3DType>(p.Value, () => DomeText[p.Key])).ToArray();

        public DomeChoice<RoofType>[] DomeRoofForms => _roofForms ??=
            Enum.GetValues<RoofType>().Select(form => new DomeChoice<RoofType>(form, () => DomeText["Roof" + form])).ToArray();

        private void DomeLocaleChanged(object sender, EventArgs e) {
            RaisePropertyChanged(nameof(DomeText));
            RaisePropertyChanged(nameof(Descriptions));
            if (_tubeChoices != null) foreach (var choice in _tubeChoices) choice.Refresh();
            if (_observatoryChoices != null) foreach (var choice in _observatoryChoices) choice.Refresh();
            if (_pierChoices != null) foreach (var choice in _pierChoices) choice.Refresh();
            if (_roofChoices != null) foreach (var choice in _roofChoices) choice.Refresh();
            if (_roofForms != null) foreach (var choice in _roofForms) choice.Refresh();
            if (_domeStyles != null) foreach (var choice in _domeStyles) choice.Refresh();
        }
    }
}