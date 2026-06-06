namespace Pilas
{
    internal class Pila
    {
        List<string> _list;

        public Pila()
        {
            _list = new List<string>();
        }

        public void Agregar(string dato)
        {
            _list.Add(dato);
        }

        public void Eliminar()
        {
            int ultimo = _list.Count - 1;
            _list.RemoveAt(ultimo);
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
