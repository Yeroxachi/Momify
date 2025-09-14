using System.Runtime.CompilerServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Momify.Cities.Application.Services;

public abstract class BaseService<TContext> where TContext : DbContext
{
    protected readonly TContext _context;
    protected readonly ILogger _logger;

    protected BaseService(TContext context, ILogger logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region Validation Methods

    protected void ArgumentNotNullOrEmpty(string value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (string.IsNullOrEmpty(value))
        {
            var status = new Status
            {
                Code = (int)Code.InvalidArgument,
                Message = "Bad request",
                Details =
                {
                    Any.Pack(new BadRequest
                    {
                        FieldViolations =
                        {
                            new BadRequest.Types.FieldViolation { Field = paramName, Description = "Value is null or empty" }
                        }
                    })
                }
            };
            throw status.ToRpcException();
        }
    }

    protected void ArgumentNotNull(object value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value == null)
        {
            var status = new Status
            {
                Code = (int)Code.InvalidArgument,
                Message = "Bad request",
                Details =
                {
                    Any.Pack(new BadRequest
                    {
                        FieldViolations =
                        {
                            new BadRequest.Types.FieldViolation { Field = paramName, Description = "Value cannot be null" }
                        }
                    })
                }
            };
            throw status.ToRpcException();
        }
    }

    #endregion

    #region Common Exceptions

    protected RpcException ThrowBadRequest(string message, string fieldName = "", string description = "")
    {
        _logger.LogWarning("BadRequest: {Message}, Field: {FieldName}", message, fieldName);

        var status = new Status
        {
            Code = (int)Code.InvalidArgument,
            Message = message,
            Details = { }
        };

        if (!string.IsNullOrEmpty(fieldName))
        {
            status.Details.Add(Any.Pack(new BadRequest
            {
                FieldViolations =
                {
                    new BadRequest.Types.FieldViolation
                    {
                        Field = fieldName,
                        Description = string.IsNullOrEmpty(description) ? "Invalid value" : description
                    }
                }
            }));
        }

        return status.ToRpcException();
    }

    protected RpcException ThrowNotFound(string resourceName, object resourceId)
    {
        var message = $"{resourceName} with id '{resourceId}' not found";
        _logger.LogWarning("NotFound: {Message}", message);

        var status = new Status
        {
            Code = (int)Code.NotFound,
            Message = message,
            Details =
            {
                Any.Pack(new ErrorInfo
                {
                    Domain = "database",
                    Reason = "ResourceNotFound",
                    Metadata = { { "resource", resourceName }, { "id", resourceId?.ToString() ?? "null" } }
                })
            }
        };

        throw status.ToRpcException();
    }

    protected RpcException ThrowForbidden(string message = "Access denied")
    {
        _logger.LogWarning("Forbidden: {Message}", message);

        var status = new Status
        {
            Code = (int)Code.PermissionDenied,
            Message = message,
            Details =
            {
                Any.Pack(new ErrorInfo
                {
                    Domain = "security",
                    Reason = "Forbidden",
                    Metadata = { { "action", "access" } }
                })
            }
        };

        throw status.ToRpcException();
    }

    protected RpcException ThrowAlreadyExists(string resourceName, object identifier)
    {
        var message = $"{resourceName} with identifier '{identifier}' already exists";
        _logger.LogWarning("AlreadyExists: {Message}", message);

        var status = new Status
        {
            Code = (int)Code.AlreadyExists,
            Message = message,
            Details =
            {
                Any.Pack(new ErrorInfo
                {
                    Domain = "database",
                    Reason = "DuplicateResource",
                    Metadata = { { "resource", resourceName }, { "identifier", identifier.ToString() } }
                })
            }
        };

        throw status.ToRpcException();
    }

    protected RpcException ThrowInternalError(Exception ex, string operationName)
    {
        _logger.LogError(ex, "Internal error during {OperationName}", operationName);

        var status = new Status
        {
            Code = (int)Code.Internal,
            Message = "An internal error occurred",
            Details =
            {
                Any.Pack(new ErrorInfo
                {
                    Domain = "server",
                    Reason = "InternalError",
                    Metadata = { { "operation", operationName } }
                })
            }
        };

        throw status.ToRpcException();
    }

    #endregion

    #region Helper Methods

    protected async Task<TEntity> FindEntityOrThrowAsync<TEntity>(object id, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        ArgumentNotNull(id, nameof(id));

        var entity = await _context.Set<TEntity>().FindAsync(new[] { id }, cancellationToken);
        if (entity == null)
        {
            ThrowNotFound(typeof(TEntity).Name, id);
        }

        return entity;
    }

    protected void ValidateEntityAccess<TEntity>(TEntity entity, Func<TEntity, bool> accessValidator, string errorMessage = "Access denied")
    {
        ArgumentNotNull(entity, nameof(entity));
        ArgumentNotNull(accessValidator, nameof(accessValidator));

        if (!accessValidator(entity))
        {
            ThrowForbidden(errorMessage);
        }
    }

    protected async Task<bool> CheckDuplicateAsync<TEntity>(Func<IQueryable<TEntity>, IQueryable<TEntity>> queryBuilder, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        ArgumentNotNull(queryBuilder, nameof(queryBuilder));

        var query = queryBuilder(_context.Set<TEntity>().AsNoTracking());
        return await query.AnyAsync(cancellationToken);
    }

    #endregion

    #region Transaction Support

    protected async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNotNull(operation, nameof(operation));

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await operation(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Transaction failed");
            throw ThrowInternalError(ex, "database transaction");
        }
    }

    #endregion
}