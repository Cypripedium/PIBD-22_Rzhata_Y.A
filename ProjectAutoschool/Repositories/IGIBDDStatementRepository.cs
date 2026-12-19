using ProjectAutoschool.Entities;

namespace ProjectAutoschool.Repositories
{
    public interface IGIBDDStatementRepository
    {
        IEnumerable<GIBDDStatement> ReadGIBDDStatements();
        void CreateGIBDDStatement(GIBDDStatement statement);
        void DeleteGIBDDStatement(int id);
    }
}