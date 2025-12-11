using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleCalc.Setting
{
    public abstract class BaseSetting<T> where T : BaseSetting<T>
    {
        protected string SettingsDirectory { get; } = "settings";
        protected abstract string FileName { get; }

        private IFileSystem _fileSystem;


        public BaseSetting(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem;

        }


        public BaseSetting<T> Load()
        {
            Type type = typeof(T);

            var loaded = LoadFromFile(getFullPath(), type);
            if (loaded != null)
            {
                return loaded;
            }

            return this;
        }

        protected BaseSetting<T>? LoadFromFile(string path, Type type)
        {
            if (_fileSystem.Exists(path))
            {
                var jsonString = _fileSystem.ReadAllText(path);
                var options = new JsonSerializerOptions
                {
                    Converters = { new JsonStringEnumConverter() }
                };
                if (!string.IsNullOrWhiteSpace(jsonString))
                {
                    try
                    {
                        return JsonSerializer.Deserialize(jsonString, type, options) as BaseSetting<T>;
                    }
                    catch (JsonException)
                    {

                        return null;
                    }
                }
            }
            return null;
        }

        public void Save()
        {
            if (!Directory.Exists(SettingsDirectory))
                Directory.CreateDirectory(SettingsDirectory);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = {
                new JsonStringEnumConverter() }
            };

            string jsonString = JsonSerializer.Serialize(this, this.GetType(), options);
            _fileSystem.WriteAllText(getFullPath(), jsonString);
        }

        public string getFullPath()
        { 
            return Path.Combine(SettingsDirectory, FileName); 
        }

        public virtual void Apply()
        {
        }
    }
}
