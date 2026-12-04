import contextlib
import importlib.util
import io
import json
import unittest
from pathlib import Path
from unittest.mock import patch
spec=importlib.util.spec_from_file_location('seed', Path(__file__).with_name('seed-sponsorship-qrcode-type.py'))
seed=importlib.util.module_from_spec(spec)
spec.loader.exec_module(seed)

class SeedChecks(unittest.TestCase):
    def run_seed(self, existing=None, duplicate=False, apply=False):
        writes=[]
        def call(command, **kwargs):
            result={}
            if command[1:3]==['sts','get-caller-identity']: result={'Account':'test-account'}
            elif 'get-item' in command:
                key=json.loads(command[command.index('--key')+1])
                item=existing if key['TypeID']['N']=='5004' else {'TypeID':{'N':'5001'},'TypeName':{'S':'ticket'},'BusinessCategory':{'S':'existing'},'Runway':{'S':'DEV'}}
                result={'Item':item} if item else {}
            elif 'query' in command: result={'Items':[{'TypeID':{'N':'5999'}}] if duplicate else []}
            elif 'put-item' in command: writes.append(command)
            return type('Result',(),{'stdout':json.dumps(result)})()
        with patch('sys.argv',['seed','--profile','test','--region','us-west-2']+(['--apply'] if apply else [])), patch.object(seed.subprocess,'run',side_effect=call), contextlib.redirect_stdout(io.StringIO()):
            seed.main()
        return writes
    def test_dry_run_never_writes(self): self.assertEqual(self.run_seed(),[])
    def test_existing_type_unchanged(self): self.assertEqual(self.run_seed({'TypeID':{'N':'5004'},'TypeName':{'S':'sponsorship_package'}},apply=True),[])
    def test_collision_rejected(self):
        with self.assertRaises(RuntimeError): self.run_seed({'TypeName':{'S':'other'}},apply=True)
    def test_duplicate_name_rejected(self):
        with self.assertRaises(RuntimeError): self.run_seed(duplicate=True,apply=True)
    def test_apply_is_conditional(self):
        writes=self.run_seed(apply=True); self.assertEqual(len(writes),1)
        command=writes[0]; self.assertIn('attribute_not_exists(TypeID)',command)
        item=json.loads(command[command.index('--item')+1]); self.assertEqual(item['TypeID'],{'N':'5004'})
        self.assertEqual(item['TypeName'],{'S':'sponsorship_package'}); self.assertEqual(item['BusinessCategory'],{'S':'existing'})
    def test_template_not_mutated(self):
        template={'TypeID':{'N':'5001'},'TypeName':{'S':'ticket'}}
        seed.sponsorship_record(template); self.assertEqual(template['TypeID']['N'],'5001')

if __name__=='__main__': unittest.main()
