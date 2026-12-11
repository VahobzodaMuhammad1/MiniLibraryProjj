using Infrastructure.Repositories.BookRepository;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;
namespace WEBapi.controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController(IBookRepository bookRepository) : ControllerBase
{
    private readonly IBookRepository  _bookRepository = bookRepository;
    [HttpGet]
    public async Task<List<Book>> GetAllBooks()
    {
        return await _bookRepository.GetAllAsync();
    }
    [HttpPost]
    public async Task<IActionResult> AddBook(Book book)
    {
        await _bookRepository.AddAsync(book);
        return Ok();
    }
    [HttpPut]
    public async Task<IActionResult> UpdateBook(Book book)
    {
        await _bookRepository.UpdateAsync(book);
        return Ok();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        await _bookRepository.DeleteAsync(id);
        return Ok();
    }
}
