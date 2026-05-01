using NexuxJob.API.DTOs.Muro;
using NexuxJob.API.Models;
using NexuxJob.API.Services.Interfaces;

public class MuroService : IMuroService
{
    private readonly IGenericRepository<Post> _postRepo;

    public MuroService(IGenericRepository<Post> postRepo)
    {
        _postRepo = postRepo;
    }

    public async Task<PostResponseDto> CrearPost(PostCreateDto dto)
    {
        // Restricción 11.3: Límite de 5MB
        if (dto.Archivo != null && dto.Archivo.Length > 5 * 1024 * 1024)
            throw new Exception("El archivo supera el límite de 5MB.");

        // Aquí iría la lógica para guardar el archivo en un storage (Azure/AWS/Local)
        string urlArchivo = await SubirArchivo(dto.Archivo);

        var nuevoPost = new Post
        {
            Contenido = dto.Contenido,
            UrlMultimedia = urlArchivo,
            FechaPublicacion = DateTime.Now,
            UsuarioId = dto.UsuarioId
        };

        await _postRepo.AddAsync(nuevoPost);
        return new PostResponseDto { /* Mapeo */ };
    }
}