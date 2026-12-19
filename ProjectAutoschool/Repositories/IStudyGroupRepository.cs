using ProjectAutoschool.Entities;

namespace ProjectAutoschool.Repositories
{
    public interface IStudyGroupRepository
    {
        IEnumerable<StudyGroup> ReadStudyGroups();
        StudyGroup ReadStudyGroupById(int id);
        void CreateStudyGroup(StudyGroup studyGroup);
        void UpdateStudyGroup(StudyGroup studyGroup);
        void DeleteStudyGroup(int id);
    }
}
