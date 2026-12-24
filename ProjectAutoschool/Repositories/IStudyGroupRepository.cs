using ProjectAutoschool.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAutoschool.Repositories
{
    // Repositories/IStudyGroupRepository.cs
    public interface IStudyGroupRepository
    {
        IEnumerable<StudyGroup> ReadStudyGroups();
        StudyGroup ReadStudyGroupById(int id);
        void CreateStudyGroup(StudyGroup studyGroup);
        void UpdateStudyGroup(StudyGroup studyGroup);
        void DeleteStudyGroup(int id);
    }
}
