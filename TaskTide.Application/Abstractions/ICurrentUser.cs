// <copyright file="ICurrentUser.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

public interface ICurrentUser
{
    Guid Id { get; }

    bool IsAuthenticated { get; }
}
