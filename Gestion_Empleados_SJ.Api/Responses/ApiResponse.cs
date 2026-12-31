using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Gestion_Empleados_SJ.Api.Responses
{
    public class ApiResponse<T>
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int Codigo { get; set; }
        public IReadOnlyList<T> Datos { get; set; } = new List<T>();
        public List<string> Errores { get; set; } = new List<string>();
        public static ApiResponse<T> Success(string mensaje, int codigo, IReadOnlyList<T>? datos = null)
        {

            return new ApiResponse<T>
            {
                Exitoso = true,
                Mensaje = mensaje,
                Codigo = codigo,
                Datos = datos ?? new List<T>(),
                Errores = new List<string>()
            };
        }

        public static ApiResponse<T> Failure(string mensaje, int codigo, List<string>? errores = null)
        {

            return new ApiResponse<T>
            {
                Exitoso = false,
                Mensaje = mensaje,
                Codigo = codigo,
                Datos =  new List<T>(),
                Errores = errores ?? new List<string>()
            };
        }
    }
}
