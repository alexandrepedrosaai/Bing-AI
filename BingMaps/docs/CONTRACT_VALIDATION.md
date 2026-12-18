# Agent contract validation

Every agent envelope must include a non-empty agent identifier and correlation identifier. Tests serialize and deserialize request envelopes for Search, Maps, Navigation, Planner, Digital Twin, and Learning Broker. Negative tests reject missing identity fields.

The suite intentionally validates transport contracts rather than agent intelligence. Mock payloads do not imply access to Bing, Copilot, Azure Maps, or internal Microsoft services.
