using ForMidtermsExamination.Entities;

namespace ForMidtermsExamination.Interfaces
{
    public interface IGenresRepository
    {
        List<Genres> GetAllGenres();
        Task<Genres?> GetGenreByIdAsync(int id);
        Genres? GetByName(string name);
        bool Exists(string name);
        void AddGenre(Genres genre);
    }
}
