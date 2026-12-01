using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebGuestBook.Models.Review;
using WebGuestBook.Repositories;

namespace WebGuestBook.Pages;

public class IndexModel : PageModel
{
    private readonly IReviewRepository _reviewRepository;

    public IndexModel(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public List<Review> Reviews { get; set; } = new();

    [BindProperty]
    public ReviewInputModel NewReview { get; set; } = new();

    public async Task OnGetAsync()
    {
        Reviews = await _reviewRepository.GetAllAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            Reviews = await _reviewRepository.GetAllAsync();
            return Page();
        }

        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (idClaim == null || !int.TryParse(idClaim.Value, out int userId))
        {
            return Challenge();
        }

        var review = new Review
        {
            UserId = userId,
            Author = User.Identity?.Name ?? "Користувач",
            Message = NewReview.Message.Trim(),
            Date = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review);
        await _reviewRepository.SaveChangesAsync();

        return RedirectToPage();
    }

    public class ReviewInputModel
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Введіть текст повідомлення.")]
        [System.ComponentModel.DataAnnotations.StringLength(1000, MinimumLength = 2, ErrorMessage = "Повідомлення має бути від 2 до 1000 символів.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Повідомлення")]
        public string Message { get; set; } = string.Empty;
    }
}