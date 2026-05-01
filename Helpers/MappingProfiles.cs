using AutoMapper;
using NexuxJob.API.Models;
using NexuxJob.API.DTOs.Auth;
using NexuxJob.API.DTOs.Candidato;
using NexuxJob.API.DTOs.Empresa;
using NexuxJob.API.DTOs.Oferta;
using NexuxJob.API.DTOs.Muro;

namespace NexuxJob.API.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            // Mappings de Usuario / Auth
            CreateMap<RegisterDto, Usuario>();

            // Mappings de Candidato
            CreateMap<Candidato, CandidatoPerfilDto>();
            CreateMap<CandidatoUpdateDto, Candidato>();

            // Mappings de Empresa
            CreateMap<Empresa, EmpresaPerfilDto>();
            CreateMap<EmpresaUpdateDto, Empresa>();

            // Mappings de Ofertas y Exámenes (Corregido con validación de nulos)
            CreateMap<Oferta, OfertaListaDto>()
                .ForMember(dest => dest.NombreEmpresa, opt => opt.MapFrom(src =>
                    src.Empresa != null ? src.Empresa.NombreEmpresa : "Sin especificar"));

            CreateMap<OfertaCreateDto, Oferta>();
            CreateMap<PreguntaTecnica, PreguntaTecnicaDto>().ReverseMap();

            // Mappings de Postulaciones y Rankings
            CreateMap<Postulacion, PostulacionResponseDto>()
                .ForMember(dest => dest.TituloOferta, opt => opt.MapFrom(src =>
                    src.Oferta != null ? src.Oferta.Titulo : "Oferta no disponible"));

            CreateMap<Postulacion, RankingDto>()
                .ForMember(dest => dest.CandidatoNombre, opt => opt.MapFrom(src =>
                    (src.Candidato != null && src.Candidato.Usuario != null) ? src.Candidato.Usuario.Nombre : "Anónimo"));

            // Mappings del Muro
            CreateMap<Post, PostResponseDto>()
                .ForMember(dest => dest.AutorNombre, opt => opt.MapFrom(src =>
                    src.Usuario != null ? src.Usuario.Nombre : "Anónimo"))
                .ForMember(dest => dest.AutorRol, opt => opt.MapFrom(src =>
                    src.Usuario != null ? src.Usuario.Role : "Usuario"));
        }
    }
}