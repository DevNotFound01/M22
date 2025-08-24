// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGBillingRepairPacket : IMessage<DGBillingRepairPacket>
    {
        private static readonly MessageParser<DGBillingRepairPacket> _parser = new MessageParser<DGBillingRepairPacket>(() => new DGBillingRepairPacket());
        
        public static MessageParser<DGBillingRepairPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGBillingRepairPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<uint> login_keys_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> LoginKeys { get { return login_keys_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString> logins_ = new Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString>();
        public Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString> Logins { get { return logins_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString> hosts_ = new Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString>();
        public Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString> Hosts { get { return hosts_; } }

        public DGBillingRepairPacket Clone() { return new DGBillingRepairPacket(this); }

        public DGBillingRepairPacket(DGBillingRepairPacket other) : this()
        {
            login_keys_.Add(other.login_keys_);
            logins_.Add(other.logins_);
            hosts_.Add(other.hosts_);
        }

        public override bool Equals(object other) { return Equals(other as DGBillingRepairPacket); }
        
        public bool Equals(DGBillingRepairPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGBillingRepairPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
