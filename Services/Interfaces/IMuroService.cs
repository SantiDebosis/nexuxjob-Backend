using NexuxJob.API.DTOs.Muro;

namespace NexuxJob.API.Services.Interfaces
{
    public interface IMuroService
    {
        Task<PostResponseDto> CrearPost(PostCreateDto dto, int usuarioId);
        Task<IEnumerable<PostResponseDto>> GetFeedSocial();
        Task EliminarPost(int postId);
        Task AgregarComentario(ComentarioDto dto);
    }
}