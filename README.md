# oddball-code-challenge-repo-1785351540783-net-c-sharp-engineer

# C Sharp Engineer Coding Challenge

## Problem Description
Hello asp,

This coding challenge is designed for a **C Sharp Engineer** position and is scoped for an **intermediate level** candidate. The exercise focuses on building and extending a small **ASP.NET Core Web API** that manages a simple task tracking workflow.

Your goal is to complete a working API by implementing business logic and one additional endpoint using clean C# and ASP.NET Core practices. The challenge is designed to be completable in **90 minutes**.

You are given a starter project with a minimal in-memory task API. The project already runs successfully. Your job is to enhance it to support filtering, validation, and summary reporting while keeping the code maintainable and easy to understand.

## Requirements
1. Complete the existing task creation and retrieval flow so that it supports the following behavior:
   - Create tasks with:
     - `title`
     - `description`
     - `status`
     - `dueDate`
   - Supported statuses must be:
     - `Todo`
     - `InProgress`
     - `Done`

2. Add validation rules:
   - `title` is required
   - `title` must not exceed 100 characters
   - `description` is optional
   - `status` must be one of the supported statuses
   - `dueDate` cannot be in the past when creating a new task

3. Implement filtering on the existing `GET /api/tasks` endpoint:
   - Optional filter by `status`
   - Optional filter by `dueBefore`
   - If both are provided, both filters should apply

4. Add a new endpoint:
   - `GET /api/tasks/summary`
   - Return a summary object containing:
     - total number of tasks
     - number of tasks in each status

5. Keep the application in-memory only:
   - Do not add a database
   - Do not add authentication

6. Write at least a few unit tests for the core task service logic.

## Technical Specifications
- Use **C#** and **ASP.NET Core Web API** only
- Keep the solution focused on technologies relevant to the C Sharp Engineer role
- Starter files are provided in:
  - `TaskApi.csproj`
  - `Program.cs`
  - `Models/TaskItem.cs`
  - `Services/TaskService.cs`
  - `Controllers/TasksController.cs`
- You may add more files if needed, such as DTOs, tests, validators, or additional models
- The API should compile and run with the provided starter code
- Use in-memory storage via the provided service
- Prefer clear structure, readability, and reasonable separation of concerns

### Expected API Behavior
#### POST `/api/tasks`
Creates a task.

Example request body:
- `title`: string
- `description`: string
- `status`: string
- `dueDate`: ISO date string

#### GET `/api/tasks`
Returns all tasks, optionally filtered by:
- `status`
- `dueBefore`

Example:
- `/api/tasks?status=Todo`
- `/api/tasks?dueBefore=2026-12-31`
- `/api/tasks?status=InProgress&dueBefore=2026-12-31`

#### GET `/api/tasks/summary`
Returns a summary such as:
- total tasks
- todo count
- in progress count
- done count

## Evaluation Criteria
You will be evaluated on:

1. **Correctness**
   - Requirements are fully implemented
   - Validation behaves as expected
   - Filtering and summary logic work correctly

2. **Code Quality**
   - Clean, readable C# code
   - Good naming and structure
   - Appropriate use of ASP.NET Core patterns

3. **API Design**
   - Clear request/response behavior
   - Proper HTTP status codes
   - Reasonable handling of invalid input

4. **Testing**
   - Unit tests cover important service behavior
   - Tests are readable and meaningful

5. **Maintainability**
   - Solution is easy to extend
   - Logic is not unnecessarily duplicated

## Submission Instructions
1. Complete the implementation in the provided starter project.
2. Add any additional files needed to finish the challenge.
3. Include instructions to run the API and tests in your submission.
4. Submit the completed project as a zip file or repository.
5. Ensure the project builds successfully before submitting.

Optional but appreciated:
- Small improvements to API structure
- Thoughtful DTO usage
- Clear test coverage for edge cases