namespace Colas
{
    internal class Cola
    {
        List<string> _list;

        public Cola()
        {
            _list = new List<string>();
        }

        public void Agregar(string dato)
        {
            _list.Add(dato);
        }

        public void Eliminar()
        {
            _list.RemoveAt(0);
        }

        public string ObtenerDatos()
        {
            string datos = string.Empty;

            foreach (string dato in _list)
            {
                datos = datos + dato + "\n";
            }

            return datos;
        }
    }
}