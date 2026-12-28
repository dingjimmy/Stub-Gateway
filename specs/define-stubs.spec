Feature: Define stubs that map requests to predetermined responses

  Rule: A stub is identified by how incoming requests are matched

    Example: Match by HTTP method and path
      Given the stub service is running on port 9090
      And a stub is configured for GET /payments/123 with response status 200 and body "paid"
      When a client sends GET http://localhost:9090/payments/123
      Then the client receives HTTP status 200
      And the response body is "paid"

    Example: Different methods on the same path are distinct
      Given stubs are configured for GET /resource returning 200 and POST /resource returning 201
      When a client sends POST http://localhost:9090/resource
      Then the client receives HTTP status 201
      When a client sends GET http://localhost:9090/resource
      Then the client receives HTTP status 200

  Rule: Stubs can match query strings when specified

    Example: Match by query parameters
      Given a stub matches GET /search?q=hello with response body "results-for-hello"
      When a client sends GET http://localhost:9090/search?q=hello
      Then the client receives response body "results-for-hello"

    Example: Different query parameters on the same path are distinct
      Given a stub matches GET /search?q=hello with response status 200 and body "results-for-hello"
      And a stub matches GET /search?q=world with response status 200 and body "results-for-world"
      When a client sends GET requests to /search?q=hello and /search?q=world
      Then the client receives HTTP status 200 and body "results-for-hello" for the hello request
      And the client receives HTTP status 200 and body "results-for-world" for the world request

  Rule: Stubs can match request headers when specified

    Example: Match by header
      Given a stub matches POST /orders with header Authorization: Bearer test-token and response status 201
      When a client sends POST http://localhost:9090/orders with header Authorization: Bearer test-token
      Then the client receives HTTP status 201

    Example: Different header values on the same path are distinct
      Given a stub matches POST /orders with header X-Tenant: north and response status 201 and body "north-order"
      And a stub matches POST /orders with header X-Tenant: south and response status 202 and body "south-order"
      When a client sends POST requests to /orders with header X-Tenant: north and X-Tenant: south
      Then the client receives HTTP status 201 and body "north-order" for the north request
      And the client receives HTTP status 202 and body "south-order" for the south request

  Rule: Stubs can match request body content when specified

    Example: Match JSON body
      Given a stub matches POST /webhook with body containing "event":"order.created" and response status 202
      When a client sends POST http://localhost:9090/webhook with body {"event":"order.created"}
      Then the client receives HTTP status 202
      When a client sends POST http://localhost:9090/webhook with body {"event":"order.cancelled"}
      Then the client receives HTTP status 404
      And the response indicates no matching stub was found

  Rule: Each stub defines a complete HTTP response

    Example: Return status, headers, and body
      Given a stub for GET /profile returns status 200, header Content-Type: application/json, and body {"id":1}
      When a client sends GET http://localhost:9090/profile
      Then the client receives HTTP status 200
      And the response includes header Content-Type: application/json
      And the response body is {"id":1}

    Example: Return empty body
      Given a stub for DELETE /session/abc returns status 204 with no body
      When a client sends DELETE http://localhost:9090/session/abc
      Then the client receives HTTP status 204
      And the response has an empty body

  Rule: Unmatched requests are observable failures for tests

    Example: No stub configured
      Given the stub service is running on port 9090
      And no stub matches GET /unknown
      When a client sends GET http://localhost:9090/unknown
      Then the client receives HTTP status 404
      And the response indicates no matching stub was found

    Example: No stub configured for different query parameters
      Given the stub service is running on port 9090
      And a stub matches GET /search?q=hello with response body "results-for-hello"
      When a client sends GET http://localhost:9090/search?q=world
      Then the client receives HTTP status 404
      And the response indicates no matching stub was found

    Example: No stub configured for different headers
      Given the stub service is running on port 9090
      And a stub matches POST /orders with header Authorization: Bearer test-token and response status 201
      When a client sends POST http://localhost:9090/orders without header Authorization
      Then the client receives HTTP status 404
      And the response indicates no matching stub was found

  Rule: Stub updates and removals take effect without restarting the service

    Example: Update changes behaviour for subsequent requests
      Given the stub service is running on port 9090
      And a stub is configured for GET /rate with response status 200 and body "1.0"
      When the stub is updated to return body "2.0"
      Then subsequent GET requests to /rate receive HTTP status 200 and body "2.0"

    Example: Remove stops matching
      Given the stub service is running on port 9090
      And a stub is configured for GET /temp with response status 200 and body "temporary"
      When the stub is removed
      Then subsequent GET requests to /temp receive HTTP status 404
      And the response indicates no matching stub was found

  Rule: Service and administrative paths are reserved and cannot be stubbed

    Example: Reject a stub for /health
      Given the stub service is running on port 9090
      When an attempt is made to register a stub for GET /health
      Then the stub registration is rejected with HTTP status 400
      And the response indicates that the path is reserved

    Example: Reject a stub for /status
      Given the stub service is running on port 9090
      When an attempt is made to register a stub for GET /status
      Then the stub registration is rejected with HTTP status 400
      And the response indicates that the path is reserved

    Example: Reject a stub under /__admin/
      Given the stub service is running on port 9090
      When an attempt is made to register a stub for GET /__admin/example
      Then the stub registration is rejected with HTTP status 400
      And the response indicates that the path is reserved

Rule: Overlapping query matches resolve by specificity or report ambiguity

    Example: A query-specific stub takes precedence over a fallback
      Given a stub matches GET /search and returns "all results"
      And a stub matches GET /search?q=books and returns "book results"
      When a client sends GET /search?q=books
      Then the response body is "book results"
      When a client sends GET /search?q=music
      Then the response body is "all results"

    Example: A stub requiring additional parameters takes precedence
      Given a stub matches GET /search?q=books and returns "book results"
      And a stub matches GET /search?q=books&lang=fr and returns "French book results"
      When a client sends GET /search?q=books&lang=fr
      Then the response body is "French book results"

    Example: Different equally specific parameters are ambiguous
      Given a stub matches GET /search?q=books
      And a stub matches GET /search?lang=fr
      When a client sends GET /search?q=books&lang=fr
      Then the response indicates an ambiguous stub match

    Example: Different values of a repeated parameter are ambiguous
      Given a stub matches GET /search?q=books
      And a stub matches GET /search?q=music
      When a client sends GET /search?q=books&q=music
      Then the response indicates an ambiguous stub match

    Example: A stub requiring both repeated values takes precedence
      Given a stub matches GET /search?q=books and returns "book results"
      And a stub matches GET /search?q=music and returns "music results"
      And a stub requires both q=books and q=music and returns "combined results"
      When a client sends GET /search?q=books&q=music
      Then the response body is "combined results"

    Example: A stub requiring repeated values matches without an unrelated parameter
      Given a stub requires both q=books and q=music and returns "combined results"
      And a stub matches GET /search?q=books&lang=fr and returns "French book results"
      When a client sends GET /search?q=books&q=music
      Then the response body is "combined results"

    Example: Incomparable requirements are ambiguous
      Given a stub requires both q=books and q=music
      And a stub matches GET /search?q=books&lang=fr
      When a client sends GET /search?q=books&q=music&lang=fr
      Then the response indicates an ambiguous stub match