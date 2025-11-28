using API.W.Movies.DAL.Models;
using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services.IServices;
using AutoMapper;

namespace API.W.Movies.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IMapper _mapper;

        public MovieService(IMovieRepository movieRepository, IMapper mapper)
        {
            _movieRepository = movieRepository;
            _mapper = mapper;
        }

        public async Task<bool> MovieExistsByIdAsync(int id)
        {
            return await _movieRepository.MovieExistsByIdAsync(id);
        }

        public async Task<bool> MovieExistsByNameAsync(string nombre)
        {
            return await _movieRepository.MovieExistsByNameAsync(nombre);
        }

        public async Task<MovieDto> CreateMovieAsync(MovieCreateUpdateDto dto)
        {
            var existsByName = await MovieExistsByNameAsync(dto.Nombre);

            if (existsByName)
                throw new InvalidOperationException($"Ya existe una película con el nombre '{dto.Nombre}'");

            var movie = _mapper.Map<Movie>(dto);

            // Establecer hora de Colombia automáticamente
            var zonaColombia = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            movie.FechaLanzamiento = TimeZoneInfo.ConvertTime(DateTime.UtcNow, zonaColombia);

            var created = await _movieRepository.CreateMovieAsync(movie);

            if (!created)
                throw new InvalidOperationException("Ocurrió un error al crear la película");

            return _mapper.Map<MovieDto>(movie);
        }

        public async Task<MovieDto> GetMovieAsync(int id)
        {
            var movie = await _movieRepository.GetMovieAsync(id);
            return _mapper.Map<MovieDto>(movie);
        }

        public async Task<ICollection<MovieDto>> GetMoviesAsync()
        {
            var movies = await _movieRepository.GetMoviesAsync();
            return _mapper.Map<ICollection<MovieDto>>(movies);
        }

        public async Task<MovieDto> UpdateMovieAsync(MovieCreateUpdateDto dto, int id)
        {
            var existing = await _movieRepository.GetMovieAsync(id);

            if (existing == null)
                throw new KeyNotFoundException($"No se encontró la película con Id {id}");

            var existsName = await _movieRepository.MovieExistsByNameAsync(dto.Nombre);

            if (existsName)
                throw new InvalidOperationException($"Ya existe una película con el nombre '{dto.Nombre}'");

            _mapper.Map(dto, existing);

            // fecha en Update sin modificar

            var updated = await _movieRepository.UpdateMovieAsync(existing);

            if (!updated)
                throw new InvalidOperationException("Ocurrió un error al actualizar la película");

            return _mapper.Map<MovieDto>(existing);
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var existing = await _movieRepository.GetMovieAsync(id);

            if (existing == null)
                throw new InvalidOperationException($"No se encontró la película con Id {id}");

            var deleted = await _movieRepository.DeleteMovieAsync(id);

            if (!deleted)
                throw new InvalidOperationException("Ocurrió un error al eliminar la película");

            return deleted;
        }
    }
}
