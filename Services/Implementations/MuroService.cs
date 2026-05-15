using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NexuxJob.API.DTOs.Muro;
using NexuxJob.API.Models;
using NexuxJob.API.Repositories.Interfaces;
using NexuxJob.API.Services.Interfaces;

namespace NexuxJob.API.Services.Implementations
{
    public class MuroService : IMuroService
    {
        private readonly IGenericRepository<Post> _postRepo;
        private readonly IMapper _mapper;

        public MuroService(IGenericRepository<Post> postRepo, IMapper mapper)
        {
            _postRepo = postRepo;
            _mapper = mapper;
        }

        public async Task<PostResponseDto> CrearPost(PostCreateDto dto, int usuarioId)
        {
            // Restricción 11.3: Límite de 5MB (Usa el nombre correcto: ArchivoMultimedia)
            if (dto.ArchivoMultimedia != null && dto.ArchivoMultimedia.Length > 5 * 1024 * 1024)
                throw new Exception("El archivo supera el límite de 5MB.");

            // Lógica simulada para la URL (Aquí conectarías con tu lógica de guardado de archivos)
            string urlArchivo = dto.ArchivoMultimedia != null ? $"/uploads/{dto.ArchivoMultimedia.FileName}" : null;

            var nuevoPost = new Post
            {
                Contenido = dto.Contenido,
                UrlMultimedia = urlArchivo,
                FechaPublicacion = DateTime.Now,
                UsuarioId = usuarioId
            };

            await _postRepo.AddAsync(nuevoPost);

            // Buscamos el post recién creado con los datos del usuario para el mapeo
            var postConDatos = await _postRepo.GetFirstOrDefaultAsync(
                p => p.Id == nuevoPost.Id,
                include: q => q.Include(p => p.Usuario)
            );

            return _mapper.Map<PostResponseDto>(postConDatos);
        }

        public async Task<IEnumerable<PostResponseDto>> GetFeedSocial()
        {
            // RF-S01: Obtener publicaciones con datos del autor
            var posts = await _postRepo.GetAllAsync(
                include: q => q.Include(p => p.Usuario)
            );

            return _mapper.Map<IEnumerable<PostResponseDto>>(posts.OrderByDescending(p => p.FechaPublicacion));
        }

        public async Task AgregarComentario(ComentarioDto dto)
        {
            // Aquí implementarías la lógica de comentarios si tenés la tabla Comentarios
            throw new NotImplementedException("Falta implementar la entidad Comentario en el DbContext");
        }

        public async Task EliminarPost(int postId)
        {
            // RF-S03: Moderación Admin
            var post = await _postRepo.GetFirstOrDefaultAsync(p => p.Id == postId);
            if (post != null)
            {
                await _postRepo.DeleteAsync(post);
            }
        }
    }
}