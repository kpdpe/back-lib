"""Register QRCodeType 5004 using existing 5001 metadata; dry-run unless --apply.
Requires the AWS CLI. Explicit profile/region avoid writing to an implicit account.
"""
import argparse
import copy
import datetime
import json
import subprocess

def sponsorship_record(ticket):
    if ticket.get('TypeID', {}).get('N') != '5001':
        raise ValueError('The existing ticket QR type 5001 is required as a template.')
    record = copy.deepcopy(ticket)
    record.update(TypeID={'N':'5004'}, TypeName={'S':'sponsorship_package'},
        Description={'S':'Sponsorship packages for events, raffles, and auctions'})
    now = datetime.datetime.now(datetime.timezone.utc).isoformat()
    record.update(CreateDate={'S':now}, LastUpdate={'S':now})
    return record

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--profile', required=True)
    parser.add_argument('--region', required=True)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    def aws(*command):
        result = subprocess.run(['aws', *command, '--profile', args.profile, '--region', args.region,
            '--output', 'json', '--no-cli-pager'], check=True, capture_output=True, text=True)
        return json.loads(result.stdout or '{}')
    identity = aws('sts','get-caller-identity')
    print('Target account:', identity['Account'], 'region:', args.region)
    def read(type_id):
        return aws('dynamodb','get-item','--table-name','QRCodeType','--consistent-read',
            '--key',json.dumps({'TypeID':{'N':str(type_id)}})).get('Item', {})
    existing = read(5004)
    if existing:
        if existing.get('TypeName', {}).get('S') != 'sponsorship_package':
            raise RuntimeError('5004 is already assigned to another type; refusing to overwrite it.')
        print('Sponsorship type 5004 already exists; no changes.')
        return
    duplicates = aws('dynamodb','query','--table-name','QRCodeType','--index-name','TypeName-index',
        '--key-condition-expression','TypeName = :name', '--expression-attribute-values',
        json.dumps({':name':{'S':'sponsorship_package'}})).get('Items', [])
    if duplicates:
        raise RuntimeError('The sponsorship name already has a different ID; reconcile it before seeding.')
    record = sponsorship_record(read(5001))
    print(json.dumps(record, indent=2))
    if not args.apply:
        print('Dry run only. Repeat with --apply to register this record.')
        return
    aws('dynamodb','put-item','--table-name','QRCodeType','--item',json.dumps(record),
        '--condition-expression','attribute_not_exists(TypeID)')
    print('Registered sponsorship_package = 5004. Existing types are unchanged.')

if __name__ == '__main__':
    main()
