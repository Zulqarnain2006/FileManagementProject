using FileManagement.Data;
using FileManagement.Model;
using Microsoft.AspNetCore.Mvc;
using System;
namespace FileManagement.Controllers;
[ApiController]
[Route("api/student")]
public class StudentController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentController(AppDbContext context)
    {
        _context = context;
    }
    [HttpPost("add")]
    public async Task<IActionResult> AddStudent(string name, IFormFile photo)
    {
        // 1. Unique file name
        string fileName = Guid.NewGuid()
            + Path.GetExtension(photo.FileName);

        // 2. Folder path
        string folderPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot/uploads/students"
        );
        //hello

        // 3. Full file path
        string fullPath = Path.Combine(folderPath, fileName);

        // 4. Save file
        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await photo.CopyToAsync(stream);
        }

        // 5. Save student
        Student student = new Student
        {
            Name = name,
            PhotoPath = "uploads/students/" + fileName
        };

        _context.Studentss.Add(student);
        await _context.SaveChangesAsync();

        return Ok("Student added");
    }
    [HttpPut("update/{id}")]
    public async Task<IActionResult> UpdatePhoto(int id, IFormFile newPhoto)
    {
        var student = await _context.Studentss.FindAsync(id);
        if (student == null) return NotFound();

        // 1. Old file delete
        if (!string.IsNullOrEmpty(student.PhotoPath))
        {
            string oldPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                student.PhotoPath
            );

            if (System.IO.File.Exists(oldPath))
                System.IO.File.Delete(oldPath);
        }

        // 2. Save new file
        string newFileName = Guid.NewGuid()
            + Path.GetExtension(newPhoto.FileName);

        string newFullPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot/uploads/students",
            newFileName
        );

        using (var stream = new FileStream(newFullPath, FileMode.Create))
        {
            await newPhoto.CopyToAsync(stream);
        }

        // 3. Update path
        student.PhotoPath = "uploads/students/" + newFileName;
         await _context.SaveChangesAsync();

        return Ok("Photo updated");
    }
    [HttpDelete("delete/{id}")]
    public   IActionResult DeleteStudent(int id)
    {
        var student =  _context.Studentss.Find(id);
        if (student == null) return NotFound();

        // File delete
        if (!string.IsNullOrEmpty(student.PhotoPath))
        {
            string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                student.PhotoPath
            );

            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }

        _context.Studentss.Remove(student);
        _context.SaveChanges();

        return Ok("Student deleted");
    }



}