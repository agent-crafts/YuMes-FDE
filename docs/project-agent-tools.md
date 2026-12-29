# Project agent tools

Owners and the project's managers can assign, remove, enable, or disable tools from the project agent's Tools tab. Changes apply only to that project agent.

Native tools can be selected from the active workspace catalog. MCP tools also require an active integration enabled for the project. Assignment enables the tool for the project agent. Removing an assignment leaves the workspace tool and other projects unchanged.

Catalog agent tool assignments provide defaults when a project agent is initialized. Editing those defaults does not change existing project assignments. Tool execution still checks the project agent, tool status, user role permissions, project membership, and MCP integration availability.

## MCP project configuration at execution

The runtime discovers remote tool schemas when preparing the agent's available tools. Project configuration values are read again at invocation time, after authorization, using the trusted project and integration identifiers. Credentials remain in the existing credential provider.

Configuration field keys must match top-level string properties in the remote tool's input schema. The runtime replaces any model-supplied value for those keys with the current project value. If any configured field is unsupported by the selected tool, or the project configuration is unavailable or invalid, invocation is denied. Tools with different input schemas may therefore require separate integration configurations or a future explicit mapping capability.

These values constrain the arguments they replace. The remote server and its credentials must still enforce resource access independently.
