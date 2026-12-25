namespace ShipPins
{
    // the map menu's texts by the game's language names: the header, then the switches in the order of the categories
    internal static class MenuTexts
    {
        private static readonly string[] English = { "ShipPins Options", "Vanilla ships", "Modded ships", "Vanilla carts", "Modded carts", "Siege carts" };

        internal static string[] In(string language)
        {
            switch (language)
            {
                case "German": return new[] { "ShipPins-Optionen", "Vanilla-Schiffe", "Mod-Schiffe", "Vanilla-Karren", "Mod-Karren", "Belagerungswagen" };
                case "French": return new[] { "Options ShipPins", "Bateaux vanilla", "Bateaux de mods", "Charrettes vanilla", "Charrettes de mods", "Engins de siège" };
                case "Spanish": return new[] { "Opciones de ShipPins", "Barcos vanilla", "Barcos de mods", "Carros vanilla", "Carros de mods", "Máquinas de asedio" };
                case "Italian": return new[] { "Opzioni ShipPins", "Navi vanilla", "Navi delle mod", "Carri vanilla", "Carri delle mod", "Macchine d'assedio" };
                case "Portuguese_Brazilian":
                case "Portuguese_European": return new[] { "Opções do ShipPins", "Barcos vanilla", "Barcos de mods", "Carroças vanilla", "Carroças de mods", "Máquinas de cerco" };
                case "Polish": return new[] { "Opcje ShipPins", "Statki z gry", "Statki z modów", "Wozy z gry", "Wozy z modów", "Machiny oblężnicze" };
                case "Czech": return new[] { "Možnosti ShipPins", "Lodě ze hry", "Lodě z modů", "Vozíky ze hry", "Vozíky z modů", "Obléhací stroje" };
                case "Dutch": return new[] { "ShipPins-opties", "Vanilla schepen", "Mod-schepen", "Vanilla karren", "Mod-karren", "Belegeringswagens" };
                case "Swedish": return new[] { "ShipPins-alternativ", "Spelets skepp", "Skepp från moddar", "Spelets kärror", "Kärror från moddar", "Belägringsmaskiner" };
                case "Turkish": return new[] { "ShipPins Seçenekleri", "Oyunun gemileri", "Mod gemileri", "Oyunun arabaları", "Mod arabaları", "Kuşatma araçları" };
                case "Russian": return new[] { "Настройки ShipPins", "Ванильные корабли", "Корабли из модов", "Ванильные телеги", "Телеги из модов", "Осадные машины" };
                case "Ukrainian": return new[] { "Налаштування ShipPins", "Ванільні кораблі", "Кораблі з модів", "Ванільні вози", "Вози з модів", "Облогові машини" };
                case "Chinese": return new[] { "ShipPins 选项", "原版船只", "模组船只", "原版推车", "模组推车", "攻城器械" };
                case "Chinese_Trad": return new[] { "ShipPins 選項", "原版船隻", "模組船隻", "原版推車", "模組推車", "攻城器械" };
                case "Japanese": return new[] { "ShipPins 設定", "バニラの船", "MODの船", "バニラの荷車", "MODの荷車", "攻城兵器" };
                case "Korean": return new[] { "ShipPins 설정", "바닐라 배", "모드 배", "바닐라 수레", "모드 수레", "공성 병기" };
                default: return English;
            }
        }
    }
}
