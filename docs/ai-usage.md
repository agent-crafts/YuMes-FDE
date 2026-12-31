# Daily AI usage

Ask YuMes and all agent playground executions share a per-user daily message allowance.
Each application-level agent run reserves one message before calling the model. Tool calls
within the run do not consume additional messages. The default allowance is 20 messages
per UTC day for every active user.

## Administration

An active workspace Owner can open Administration → Users → AI usage for an account.
The Owner can change the daily limit (0–10,000), disable AI access, or reset today's
usage. The allowance renews at 00:00 UTC. Account activation and project permissions
remain independent requirements.

The application enforces reservations in PostgreSQL under a user-row lock. Concurrent
requests share the same allowance. Failed model runs and unsuccessful HTTP responses
release their own reservations. A process crash can leave a reservation counted until
the next UTC day or an Owner resets the usage. Resetting removes today's reservations,
including any currently running requests.

## Deployment

Apply the AddAiUsage migration through the normal controlled migration process before
deploying the application. Back up the database and review the generated SQL first.
Existing users receive the default allowance without a data backfill.

Message allowances are not provider spending limits. A single run can consume multiple
model or tool calls. Configure provider spending controls separately for a public demo.
Usage entries contain user IDs and dates only. Define a retention policy before a
long-running production rollout.
