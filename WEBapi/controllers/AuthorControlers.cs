using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.AuthorRepository;
using Microsoft.AspNetCore.Mvc;
namespace WEBapi.controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthorControlers(IAuthorRepository authorRepository) : ControllerBase
{
    
private readonly IAuthorRepository _authorRepository = authorRepository;
[HttpGet]
public async Task<List<Author>> GetAll()
{
    return await _authorRepository.GetAllAsync();
}

[HttpPost]
public async Task<IActionResult> AddAuthor(Author author)
{
    await _authorRepository.AddAsync(author);
    return Ok();
}
[HttpPut]
public async Task<IActionResult> UpdateAuthor(Author author)
{
    await _authorRepository.UpdateAsync(author);
    return Ok();
}
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteAuthor(int id)
{
    await _authorRepository.DeleteAsync(id);
    return Ok();
}
}