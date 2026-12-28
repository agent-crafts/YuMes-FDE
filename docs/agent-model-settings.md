# Provider models and agent model settings

Owners manage approved OpenAI model IDs under **Administration → Models**. Add a model with its display name, supported reasoning efforts and temperature support. The provider and model ID cannot be changed after creation. Disable a model to prevent its selection in new draft saves.

The agent draft editor lists enabled models and uses their configured capabilities to validate optional reasoning effort and temperature overrides. Blank overrides use provider defaults. Temperature overrides retain the existing 0–1 range and two-decimal precision. Administrators must verify capabilities against the provider and deployment.

Existing catalog and project versions keep their saved model ID and settings when a provider model is edited or disabled. Existing versions continue to run with those settings. To edit a draft using an unregistered or disabled model, select an enabled model first. The migration creates an empty provider_models table. Register the models in use before saving new drafts.

Provider credentials remain in the existing provider configuration. This page does not manage credentials or per-project model access.
