using AutoMapper;
using Proyecto.API.DTOs;
using Proyecto.Datos.Models;

namespace Proyecto.API.Mapper

{
    public class CancionMapper : Profile
    {
        public CancionMapper() 
        {
            //De dto a cancion
            CreateMap<CancionDto, Cancion>();

            //De cancion a dto
            CreateMap<Cancion, CancionDto>();
        }
        
    }
}
