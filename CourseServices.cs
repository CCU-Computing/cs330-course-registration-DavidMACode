using System;
using System.Collections.Generic;
using System.Data;

namespace cs330_proj1
{
    public class CourseServices
    {
        private CourseRepository repo = new CourseRepository();


        //As a student, I want to search for course offerings that meet core goals 
        // so that I can register easily for courses that meet my program requirements
         public List<CourseOffering> getOfferingsByGoalIdAndSemester(string theGoalId, string semester){
    // Pull offerings from the repo (your in-memory "database")
  
   return new List<CourseOffering>();

    }
   public List<CourseOffering> getCourseOfferingsBySemester(string semesterOrYear)
{
    List<CourseOffering> results = new List<CourseOffering>();

    foreach (CourseOffering o in repo.Offerings)
    {
        // If you pass "Spring 2021" => exact-ish match
        // If you pass "2021" => year-only filter
        if (o.Semester != null && o.Semester.Contains(semesterOrYear))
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
