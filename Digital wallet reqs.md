Requirements:



1. Receive money 

   * Handle webhook repetition (idempotency) and ability to stop processing (ingestion)
   * parse webhook payload for each bank (separate endpoints) - ensure each line in the payload is a single transaction
   * data processing of the webhook payload after parsing
   * set client balance in db based on the received amount



2\. Send money

   * Generate XML based on the request details

