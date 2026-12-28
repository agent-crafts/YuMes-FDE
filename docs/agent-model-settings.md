# Agent model settings

Catalog and project agent versions store a model identifier and optional reasoning effort and temperature overrides. A missing override leaves the provider default in effect. Existing temperatures are preserved by the migration.

The editor shows reasoning effort alongside the model and temperature under Advanced settings. Known OpenAI model IDs and dated snapshots use the compatibility rules in `OpenAIModelSettings`. Custom deployment names are accepted, but their capabilities cannot be inferred. Verify overrides against the deployment before publishing.

The initial supported effort values are None, Low, Medium, High and Extra high where the model supports them. Temperature overrides retain the existing 0–1 range and two-decimal precision. The OpenAI API may reject unsupported settings or ignore them, so update the compatibility rules when enabling new models.

Settings are copied with a catalog version when initializing a project agent. Changes to a catalog version do not change existing project versions. Playground and saved conversation execution use the settings of the selected version.
