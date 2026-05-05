using BooksIo2026.Data;
using BooksIo2026.Data.Interfaces;
using BooksIo2026.Data.Repositories;
using BooksIo2026.Entities;
using BooksIo2026.Service.DTOs.Publisher;
using BooksIo2026.Service.Interfaces;
using BooksIo2026.Service.Mappers;
using BooksIo2026.Service.Validators;
using FluentValidation;

namespace BooksIo2026.Service.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly IPublisherRepository _repository;
        private readonly IValidator<Publisher> _validator;
        private readonly IUnitOfWork _unitOfWork;

        public PublisherService(IPublisherRepository repository,
            IValidator<Publisher> validator,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _validator = validator;
            _unitOfWork = unitOfWork;
        }

        public (bool Success, List<string> Errors) Add(PublisherCreateDto publisherDto)
        {
            var publisher = PublisherMapper.toEntity(publisherDto);

            var result = _validator.Validate(publisher);
            if (!result.IsValid)
            {
                var errors = result.Errors.Select(e => e.ErrorMessage).ToList();
                return (false, errors);
            }

            if (!_repository.Exist(publisher.Name))
            {
                try
                {
                    _repository.Add(publisher);
                    _unitOfWork.Save();
                    return (true, new List<string>());
                }
                catch (Exception)
                {
                    return (false, new List<string>() { "Database error" });
                }
            }
            else
            {
                return (false, new List<string>() { "Publisher already exist!!!" });
            }
        }

        public (bool Success, List<string> Errors) Delete(int id)
        {
            try
            {
                _repository.Delete(id);
                _unitOfWork.Save();
                return (true, new List<string>());
            }
            catch (Exception)
            {
                return (false, new List<string>() { "Database error" });
            }
        }

        public List<PublisherListDto> GetAll()
        {
            return _repository.GetAll()
                .Select(p => PublisherMapper
                .ToPublisherListDto(p))
                .ToList();
        }

        public PublisherDetailsDto? GetById(int id)
        {
            var publisher = _repository.GetById(id);
            if (publisher == null) return null;
            return PublisherMapper.toPublisherDetailsDto(publisher);
        }

        public PublisherUpdateDto? GetForUpdate(int id)
        {
            var publisher = _repository.GetById(id);
            if (publisher == null) return null;
            return PublisherMapper.ToPublisherUpdateDto(publisher);
        }

        public (bool Success, List<string> Errors) Update(PublisherUpdateDto publisherDto)
        {
            Publisher? publisher = _repository.GetById(publisherDto.PublisherId);
            if (publisher == null)
            {
                return (false, new List<string>() { "Publisher Not Found!!!" });
            }

            publisher.Name = publisherDto.Name;

            var result = _validator.Validate(publisher);
            if (!result.IsValid)
            {
                var errors = result.Errors.Select(e => e.ErrorMessage).ToList();
                return (false, errors);
            }

            if (!_repository.Exist(publisher.Name, publisher.PublisherId))
            {
                try
                {
                    //_repository.Update(publisher);
                    _unitOfWork.Save();
                    return (true, new List<string>());
                }
                catch (Exception)
                {
                    return (false, new List<string>() { "Database error" });
                }
            }
            else
            {
                return (false, new List<string>() { "Publisher already exist!!!" });
            }
        }
    }
}
