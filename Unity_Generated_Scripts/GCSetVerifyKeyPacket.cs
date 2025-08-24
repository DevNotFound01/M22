// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCSetVerifyKeyPacket : IMessage<GCSetVerifyKeyPacket>
    {
        private static readonly MessageParser<GCSetVerifyKeyPacket> _parser = new MessageParser<GCSetVerifyKeyPacket>(() => new GCSetVerifyKeyPacket());
        
        public static MessageParser<GCSetVerifyKeyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCSetVerifyKeyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint verify_key_;
        public uint VerifyKey
        {
            get { return verify_key_; }
            set { verify_key_ = value; }
        }

        public GCSetVerifyKeyPacket Clone() { return new GCSetVerifyKeyPacket(this); }

        public GCSetVerifyKeyPacket(GCSetVerifyKeyPacket other) : this()
        {
            verify_key_ = other.verify_key_;
        }

        public override bool Equals(object other) { return Equals(other as GCSetVerifyKeyPacket); }
        
        public bool Equals(GCSetVerifyKeyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCSetVerifyKeyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
