-- Roll back MATJARI migration 0013.
DELETE FROM public.permissions
WHERE key IN ('orders.read', 'orders.manage')
  AND id IN (
      '6c1c6e4b-5d4b-4c8a-9a7f-7d7a3a2f0011',
      '6c1c6e4b-5d4b-4c8a-9a7f-7d7a3a2f0012'
  );
