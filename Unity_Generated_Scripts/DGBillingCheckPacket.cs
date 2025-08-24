// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGBillingCheckPacket : IMessage<DGBillingCheckPacket>
    {
        private static readonly MessageParser<DGBillingCheckPacket> _parser = new MessageParser<DGBillingCheckPacket>(() => new DGBillingCheckPacket());
        
        public static MessageParser<DGBillingCheckPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGBillingCheckPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<uint> keys_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Keys { get { return keys_; } }

        public DGBillingCheckPacket Clone() { return new DGBillingCheckPacket(this); }

        public DGBillingCheckPacket(DGBillingCheckPacket other) : this()
        {
            keys_.Add(other.keys_);
        }

        public override bool Equals(object other) { return Equals(other as DGBillingCheckPacket); }
        
        public bool Equals(DGBillingCheckPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGBillingCheckPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
