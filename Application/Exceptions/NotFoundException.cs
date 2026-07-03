namespace Application.Exceptions;

public class NotFoundException(string message, Guid id) : Exception($"{message} {id} not found");
