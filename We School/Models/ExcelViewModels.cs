using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace We_School.Models;

public sealed class StudentImportViewModel
{
    [Range(1, int.MaxValue)]
    public int ClassId { get; set; }

    [Display(Name = "Excel workbook (.xlsx)")]
    public IFormFile? File { get; set; }

    public IReadOnlyList<SelectListItem> Classes { get; set; } = [];
    public int? ImportedCount { get; set; }
    public IReadOnlyList<string> Errors { get; set; } = [];
}
