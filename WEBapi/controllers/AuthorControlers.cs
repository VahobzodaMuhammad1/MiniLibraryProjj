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
public async Task<IActionResult> AddAuthor(AuthorDTO author)
{
    var a = new AuthorControlers()
    {
        name = author.Name,
        country = author.Country
    };
    await _authorRepository.AddAsync(a);
    return Ok();
}
[HttpPut]
public async Task<IActionResult> UpdateAuthor(UpdateAuthorDTO author)
{
    var a = new Author()
    {
        Id = author.Id,
        name = author.Name,
        country = author.Country
    };
    await _authorRepository.UpdateAsync(a);
    return Ok();
}
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteAuthor(int id)
{
    await _authorRepository.DeleteAsync(id);
    return Ok();
}
}