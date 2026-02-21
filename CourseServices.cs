using System;
using System.Collections.Generic;

namespace cs330_proj1
{
    public class CourseServices
    {
        private CourseRepository repo = new CourseRepository();


        //As a student, I want to search for course offerings that meet core goals 
        // so that I can register easily for courses that meet my program requirements
         public List<CourseOffering> getOfferingsByGoalIdAndSemester(String theGoalId, String semester) {
          //finish this method during the tutorial 
          return new List<CourseOffering>();
        }
        public List<CourseOffering> getCourseOfferingsBySemesterAndDept(string semester, string dept)
{
    List<CourseOffering> results = new List<CourseOffering>();

    foreach (CourseOffering o in repo.Offerings)
    {
        // Defensive checks so you don't crash if something is null
        if (o == null || o.Semester == null || o.TheCourse == null || o.TheCourse.Name == null)
            continue;

      bool semesterMatch = o.Semester.IndexOf(semester, StringComparison.OrdinalIgnoreCase) >= 0;
       string courseDept = o.TheCourse.Name.Split(' ')[0];   // "ARTD" from "ARTD 201"
        bool deptMatch = courseDept.Equals(dept, StringComparison.OrdinalIgnoreCase);



        if (semesterMatch && deptMatch)
        {
            results.Add(o);
        }
    }

    return results;
}
        
        //Add more service functions here, as needed, for the project

        /* As a student, I want to see all available courses so that I know what my options are */

        /* As a student, I want to see all course offerings by semester, so that I can choose from what's
           available to register for next semester */

        /* As a student I want to see all course offerings by semester and department so that I can 
        choose major courses to register for */

        /* As a student I want to see all courses that meet a core goal, so that I can plan out
           my courses over the next few semesters and choose core courses that make sense for me */

        /* As a student I want to find a course that meets two different core goals, so that I can
        "feed two birds with one seed" (save time by taking one class that will fulfill two 
          requirements */

        /* As a freshman adviser, I want to see all the core goals which do not have any course offerings 
           for a given semester, so that I can work with departments to get some courses offered
           that students can take to meet those goals */

        
     }
}
