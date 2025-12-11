namespace ConsoleCalc.Setting
{
    public interface IFileSystem
    {
        public bool Exists(string path);

        public string ReadAllText(string path);

        public void WriteAllText(string fullPath, string jsonString);
    }
}
