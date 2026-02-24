using System;
using Volo.Abp.Application.Dtos;

namespace Acme.BookStore.Books;

public class BookDto : AuditedEntityDto<Guid> //rkr: we can use AuditedEntityDto if we want to show the creation/modification time and creator/modifier user of the book. Otherwise, we can just use EntityDto.
{
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; }

    public string Name { get; set; }

    public BookType Type { get; set; }

    public DateTime PublishDate { get; set; }

    public float Price { get; set; }
}
