// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGAuthLoginPacket : IMessage<DGAuthLoginPacket>
    {
        private static readonly MessageParser<DGAuthLoginPacket> _parser = new MessageParser<DGAuthLoginPacket>(() => new DGAuthLoginPacket());
        
        public static MessageParser<DGAuthLoginPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGAuthLoginPacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool result_;
        public bool Result
        {
            get { return result_; }
            set { result_ = value; }
        }

        public DGAuthLoginPacket Clone() { return new DGAuthLoginPacket(this); }

        public DGAuthLoginPacket(DGAuthLoginPacket other) : this()
        {
            result_ = other.result_;
        }

        public override bool Equals(object other) { return Equals(other as DGAuthLoginPacket); }
        
        public bool Equals(DGAuthLoginPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGAuthLoginPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
