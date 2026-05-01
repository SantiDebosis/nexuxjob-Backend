namespace ConexionLaboralIT.API.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }

        public ApiResponse(int statusCode, string? message = null)
        {
            StatusCode = statusCode;
            Message = message ?? GetDefaultMessageForStatusCode(statusCode);
        }

        private string GetDefaultMessageForStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => "Has realizado una petición incorrecta (Bad Request).",
                401 => "No estás autorizado (Unauthorized).",
                403 => "No tienes permisos para realizar esta acción.",
                404 => "El recurso solicitado no fue encontrado.",
                500 => "Error interno en el servidor de Conexión Laboral IT.",
                _ => "Ha ocurrido un error inesperado."
            };
        }
    }
}