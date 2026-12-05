using Lesson8.Exceptions;
using Lesson8.Filters;
using Lesson8.Model;
using Lesson8.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lesson8.Controllers;

[ApiController]
[Route("[controller]")]
[ServiceFilter(typeof(CacheResourceFilter))]
public class ProductsController(IProductRepository productRepository) : ControllerBase
{
    /// <summary>
    /// Получить список всех товаров.
    /// </summary>
    /// <remarks>
    /// Пример запроса:
    ///
    ///     GET /Product
    ///
    /// </remarks>
    /// <returns>Коллекция всех товаров.</returns>
    /// <response code="200">Список товаров успешно получен.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        await Task.Delay(1000);


        var products = new List<Product>();

        return Ok(products);
    }

    /// <summary>
    /// Получить товар по его идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор (GUID) товара.</param>
    /// <returns>Найденный товар.</returns>
    /// <response code="200">Товар найден и возвращён.</response>
    /// <response code="404">Товар с указанным идентификатором не найден.</response>
    /// <response code="400">Некорректный запрос.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Product>> GetById(Guid id)
    {
        try
        {
            return await productRepository.GetByIdAsync(id);
        }
        catch (NotFoundException ex)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            return BadRequest();
        }
    }

    /// <summary>
    /// Создать новый товар.
    /// </summary>
    /// <param name="product">Данные создаваемого товара.</param>
    /// <returns>Результат операции создания.</returns>
    /// <response code="201">Товар успешно создан.</response>
    /// <response code="400">Некорректные данные товара.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Create(Product product)
    {   
        try
        {
            await productRepository.CreateAsync(product);
        }
        catch (Exception ex)
        {
            
        }

        
        return Created();
    }

    /// <summary>
    /// Обновить существующий товар.
    /// </summary>
    /// <param name="product">Товар с обновлёнными данными (должен содержать существующий Id).</param>
    /// <returns>Результат операции обновления.</returns>
    /// <response code="204">Товар успешно обновлён.</response>
    /// <response code="404">Товар с указанным идентификатором не найден.</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(Product product)
    {
        try
        {
            await productRepository.UpdateAsync(product);
        }
        catch (NotFoundException ex)
        {
            return NotFound();
        }
        catch (Exception ex)
        {

        }

        return NoContent();
    }

    /// <summary>
    /// Удалить товар по идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор (GUID) товара.</param>
    /// <returns>Результат операции удаления.</returns>
    /// <response code="204">Товар успешно удалён.</response>
    /// <response code="404">Товар с указанным идентификатором не найден.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Remove(Guid id)
    {
        try
        {
            await productRepository.RemoveAsync(id);
        }
        catch (NotFoundException ex)
        {
            return NotFound();
        }
        catch (Exception ex)
        {

        }

        return NoContent();
    }
}