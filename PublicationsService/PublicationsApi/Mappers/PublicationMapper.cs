using WebApplication2.Models;
using WebApplication2.DTOs;

namespace WebApplication2.Mappers
{
    public static class PublicationMapper
    {
        public static PublicationDto ToDto(Publication publication)
        {
            return new PublicationDto
            {
                Id = publication.Id,
                IdChercheur = publication.IdChercheur,
                PublishedAt = publication.PublishedAt,
                Title = publication.Title
            };
        }

        public static ArticleDto ToDto(Article article)
        {
            return new ArticleDto
            {
                Id = article.Id,
                IdChercheur = article.IdChercheur,
                PublishedAt = article.PublishedAt,
                Title = article.Title,
                Journal = article.Journal,
                Doi = article.Doi,
                Volume = article.Volume
            };
        }

        public static ChapitreDto ToDto(Chapitre chapitre)
        {
            return new ChapitreDto
            {
                Id = chapitre.Id,
                IdChercheur = chapitre.IdChercheur,
                PublishedAt = chapitre.PublishedAt,
                Title = chapitre.Title,
                BookTitle = chapitre.BookTitle,
                Editor = chapitre.Editor,
                Isbn = chapitre.Isbn
            };
        }

        public static CommunicationDto ToDto(Communication communication)
        {
            return new CommunicationDto
            {
                Id = communication.Id,
                IdChercheur = communication.IdChercheur,
                PublishedAt = communication.PublishedAt,
                Title = communication.Title,
                Conference = communication.Conference,
                Location = communication.Location
            };
        }

        public static Article ToEntity(CreateArticleDto dto)
        {
            return new Article
            {
                IdChercheur = dto.IdChercheur,
                PublishedAt = dto.PublishedAt,
                Title = dto.Title,
                Journal = dto.Journal,
                Doi = dto.Doi,
                Volume = dto.Volume
            };
        }

        public static Chapitre ToEntity(CreateChapitreDto dto)
        {
            return new Chapitre
            {
                IdChercheur = dto.IdChercheur,
                PublishedAt = dto.PublishedAt,
                Title = dto.Title,
                BookTitle = dto.BookTitle,
                Editor = dto.Editor,
                Isbn = dto.Isbn
            };
        }

        public static Communication ToEntity(CreateCommunicationDto dto)
        {
            return new Communication
            {
                IdChercheur = dto.IdChercheur,
                PublishedAt = dto.PublishedAt,
                Title = dto.Title,
                Conference = dto.Conference,
                Location = dto.Location
            };
        }

        public static void UpdateEntity(Article entity, UpdateArticleDto dto)
        {
            entity.IdChercheur = dto.IdChercheur;
            entity.PublishedAt = dto.PublishedAt;
            entity.Title = dto.Title;
            entity.Journal = dto.Journal;
            entity.Doi = dto.Doi;
            entity.Volume = dto.Volume;
        }

        public static void UpdateEntity(Chapitre entity, UpdateChapitreDto dto)
        {
            entity.IdChercheur = dto.IdChercheur;
            entity.PublishedAt = dto.PublishedAt;
            entity.Title = dto.Title;
            entity.BookTitle = dto.BookTitle;
            entity.Editor = dto.Editor;
            entity.Isbn = dto.Isbn;
        }

        public static void UpdateEntity(Communication entity, UpdateCommunicationDto dto)
        {
            entity.IdChercheur = dto.IdChercheur;
            entity.PublishedAt = dto.PublishedAt;
            entity.Title = dto.Title;
            entity.Conference = dto.Conference;
            entity.Location = dto.Location;
        }
    }
}

