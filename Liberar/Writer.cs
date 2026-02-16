using System;
using System.IO;

namespace Liberar
{
    public class Writer : IDisposable
    {
        private string _path;
        private StreamWriter _file;

        // Constructor que corrige la llamada en Program.cs: new Writer(path)
        public Writer(string path)
        {
            _path = path ?? throw new ArgumentNullException(nameof(path));
            _file = new StreamWriter(_path, append: true);
        }

        // Firma existente proporcionada en el contexto
        public void Write(string text)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            _file.Write(text);
            _file.Flush();
        }

        // Permite liberar recursos correctamente
        public void Dispose()
        {
            _file?.Dispose();
            _file = null;
        }
    }
}
