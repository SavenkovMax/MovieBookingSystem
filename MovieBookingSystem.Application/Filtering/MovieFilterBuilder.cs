using MovieBookingSystem.Domain.Entities;
using MovieBookingSystem.Domain.Models;
using System.Linq.Expressions;

namespace MovieBookingSystem.Application.Filtering;

public static class MovieFilterBuilder
{
    public static Expression<Func<Movie, bool>> BuildFilterExpression(MovieSearchCriteria filter)
    {
        var parameter = Expression.Parameter(typeof(Movie), "x");

        Expression combinedExp = Expression.Constant(true);

        if (!string.IsNullOrEmpty(filter.Title))
        {
            combinedExp = Expression.AndAlso(combinedExp, HandleTitleContainsExpression(parameter, filter.Title));
        }

        if (!string.IsNullOrEmpty(filter.Language))
        {
            combinedExp = Expression.AndAlso(combinedExp, HandleLanguageEqualExpression(parameter, filter.Language));
        }

        if (filter.DurationInMinutes is not null)
        {
            if (filter.DurationInMinutes.Min is not null)
            {
                combinedExp = Expression.AndAlso(combinedExp, 
                    HandleMinDurationExpression(parameter, filter.DurationInMinutes.Min));
            }

            if (filter.DurationInMinutes.Max is not null)
            {
                combinedExp = Expression.AndAlso(combinedExp,
                    HandleMaxDurationExpression(parameter, filter.DurationInMinutes.Max));
            }
        }

        if (filter.Genres is not null && filter.Genres.Length != 0)
        {
            combinedExp = Expression.AndAlso(combinedExp, HandleGenresExpression(parameter, filter.Genres));
        }

        return Expression.Lambda<Func<Movie, bool>>(combinedExp, parameter);
    }

    private static Expression HandleTitleContainsExpression(ParameterExpression parameter, string title)
    {
        var memberExp = Expression.Property(parameter, nameof(Movie.Title));
        var constant = Expression.Constant(title);
        var constainsMethod = typeof(string)
            .GetMethods()
            .First(x => x.Name == "Contains" && x.GetParameters().Length == 2);
        var containsCall = Expression.Call(memberExp, constainsMethod, constant);

        return containsCall;
    }

    private static Expression HandleLanguageEqualExpression(ParameterExpression parameter, string language)
    {
        var memberExp = Expression.Property(parameter, nameof(Movie.Language));
        var constant = Expression.Constant(language);
        
        return Expression.Equal(memberExp, constant);
    }

    private static Expression HandleMinDurationExpression(ParameterExpression parameter, int? minDuration)
    {
        var memberExp = Expression.Property(parameter, nameof(Movie.DurationInMinutes));
        var constant = Expression.Constant(minDuration);
        
        return Expression.GreaterThanOrEqual(memberExp, constant);
    }

    private static Expression HandleMaxDurationExpression(ParameterExpression parameter, int? maxDuration)
    {
        var memberExp = Expression.Property(parameter, nameof(Movie.DurationInMinutes));
        var constant = Expression.Constant(maxDuration);

        return Expression.LessThanOrEqual(memberExp, constant);
    }

    private static Expression HandleGenresExpression(ParameterExpression parameter, string[] genres)
    {
        var memberExp = Expression.Property(parameter, nameof(Movie.Genres));
        Expression orExp = Expression.Constant(false);
        var containsMethod = typeof(Enumerable)
            .GetMethods()
            .First(x => x.Name == "Contains" && x.GetParameters().Length == 2)
            .MakeGenericMethod(typeof(string));

        foreach (var genre in genres)
        {
            var constant = Expression.Constant(genre);
            var containsCall = Expression.Call(null, containsMethod, memberExp, constant);
            orExp = Expression.OrElse(orExp, containsCall);
        }

        return orExp;
    }
}
