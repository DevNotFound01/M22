// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGBillingLoginPacket : IMessage<DGBillingLoginPacket>
    {
        private static readonly MessageParser<DGBillingLoginPacket> _parser = new MessageParser<DGBillingLoginPacket>(() => new DGBillingLoginPacket());
        
        public static MessageParser<DGBillingLoginPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGBillingLoginPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<uint> login_keys_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> LoginKeys { get { return login_keys_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> logins_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Logins { get { return logins_; } }

        public DGBillingLoginPacket Clone() { return new DGBillingLoginPacket(this); }

        public DGBillingLoginPacket(DGBillingLoginPacket other) : this()
        {
            login_keys_.Add(other.login_keys_);
            logins_.Add(other.logins_);
        }

        public override bool Equals(object other) { return Equals(other as DGBillingLoginPacket); }
        
        public bool Equals(DGBillingLoginPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGBillingLoginPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
