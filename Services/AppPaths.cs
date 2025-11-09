using System.IO;

namespace KaHoodLabb3
{
    // Sökvägar för appen. Sparar i %LOCALAPPDATA%\KaHoodLabb3 (Lab-krav).
    public static class AppPaths
    {
        public static string AppFolder
        {
            get
            {
                string baseFolder = System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
                string folder = Path.Combine(baseFolder, "KaHoodLabb3");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);
                return folder;
            }
        }
    }
}


