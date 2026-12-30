# Project agent tools

Owners and the project's managers can assign, remove, enable, or disable tools from the project agent's Tools tab. Changes apply only to that project agent.

Native tools can be selected from the active workspace catalog. MCP tools also require an active integration enabled for the project. Assignment enables the tool for the project agent. Removing an assignment leaves the workspace tool and other projects unchanged.

Catalog agent tool assignments provide defaults when a project agent is initialized. Editing those defaults does not change existing project assignments. Tool execution still checks the project agent, tool status, user role permissions, project membership, and MCP integration availability.

## MCP connection and tool arguments

The integration defines the shared MCP endpoint and transport. Each project manages its own authentication credentials and integration availability. Tool discovery reads the server's advertised tool schemas. Assignments and authorization determine which tools an agent may use.

Tool arguments are supplied by the agent at invocation time. Legacy project configuration fields are not required for activation and are not injected into tool arguments. Existing stored values are retained for compatibility.

Owners can define shared non-secret project configuration fields in the integration's Configurations tab. Each field has a unique key, a display label and an optional placeholder. Definitions do not bind values directly to MCP tool arguments.

Project configuration fields are optional. The editor displays one blank row when no fields exist. Owners can save an empty set.

Project integration details are available from the project's Integrations list. Managers enter non-secret values on the project page and manage credentials and availability there. The runtime supplies declared values from enabled integrations as context for agents with authorized tools from that integration. The model uses this context to construct tool arguments. This context does not enforce a remote repository boundary.
