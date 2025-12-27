using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCWithADO.Models; 

namespace MVCWithADO.Controllers
{
    public class StudentController : Controller
    {
        StudentDAL dal=new StudentDAL();

        //Action Method for Displaying List of Students Record
        public ViewResult DisplayStudents()
        {
            var student = dal.SelectStudent(null, true);
            return View(student);
        }

        //Action Method for Displaying Student Details
        public ViewResult DisplayStudent(int Sid)
        {
            var student = dal.SelectStudent(Sid, true)[0];
            return View(student);
        }

        #region Action Method for Adding New Student
        [HttpGet]
        public ViewResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public RedirectToRouteResult AddStudent(Student student,HttpPostedFileBase selectedFile)
        {
            if(selectedFile!=null)
            {
                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);
                selectedFile.SaveAs(folderPath + selectedFile.FileName);
                student.Photo = selectedFile.FileName;
            }
            dal.InsertStudent(student);
            return RedirectToAction("DisplayStudents");
        }
        #endregion

        #region Action Method for Updating Student Details
        public ViewResult EditStudent(int Sid)
        {
            var student = dal.SelectStudent(Sid, true)[0];
            TempData["Photo"] = student.Photo;
            return View(student);
        }
        public RedirectToRouteResult UpdateStudent(Student student,HttpPostedFileBase selectedFile)
        {
            if (selectedFile != null)
            {
                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);
                selectedFile.SaveAs(folderPath + selectedFile.FileName);
                student.Photo = selectedFile.FileName;
            }
            else if (TempData["Photo"]!=null)
            {
                student.Photo = TempData["Photo"].ToString();
            }
            dal.UpdateStudent(student);
            return RedirectToAction("DisplayStudents");
        }
        #endregion

        //Action Method for Deleting Student Record
        public RedirectToRouteResult DeleteStudent(int Sid)
        {
            dal.DeleteStudent(Sid);
            return RedirectToAction("DisplayStudents");
        }
    }
}