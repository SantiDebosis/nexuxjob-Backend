using NexuxJob.API.DTOs.Muro;

public interface IMuroService
{
    Task<PostResponseDto> CrearPost(PostCreateDto dto); // RF-S01
    Task<IEnumerable<PostResponseDto>> GetFeedSocial();
    Task AgregarComentario(ComentarioDto dto); // RF-S02
    Task EliminarPost(int postId); // RF-S03 (Moderación Admin)
}