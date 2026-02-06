namespace SupportTickets.Api.Infrastructure

{
        public static class CurrentUserAccessor
        {
            public static CurrentUser FromHeaders(HttpRequest request)
            {
                if (!request.Headers.TryGetValue("X-User-Id", out var uid) || !int.TryParse(uid, out var userId))
                    throw new InvalidOperationException("Missing/invalid X-User-Id header");

                if (!request.Headers.TryGetValue("X-User-Role", out var role))
                    throw new InvalidOperationException("Missing X-User-Role header");

                return new CurrentUser { UserId = userId, Role = role.ToString() };
            }
        }
   }

