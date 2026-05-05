using BooksIo2026.Entities;
using BooksIo2026.Service.DTOs.Publisher;

namespace BooksIo2026.Service.Mappers
{
    public static class PublisherMapper
    {
        public static PublisherListDto ToPublisherListDto(Publisher publisher)
        {
            return new PublisherListDto
            {
                PublisherId = publisher.PublisherId,
                Name = publisher.Name
            };
        }

        public static PublisherUpdateDto ToPublisherUpdateDto(Publisher publisher)
        {
            return new PublisherUpdateDto
            {
                PublisherId = publisher.PublisherId,
                Name = publisher.Name
            };
        }

        public static Publisher toEntity(PublisherUpdateDto publisherDto)
        {
            return new Publisher
            {
                PublisherId = publisherDto.PublisherId,
                Name = publisherDto.Name
            };
        }

        public static PublisherDetailsDto toPublisherDetailsDto(Publisher publisher)
        {
            return new PublisherDetailsDto
            {
                PublisherId = publisher.PublisherId,
                Name = publisher.Name
            };
        }

        public static Publisher toEntity(PublisherCreateDto publisherDto)
        {
            return new Publisher
            {
                Name = publisherDto.Name
            };
        }
    }
}