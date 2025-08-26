// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGBlockExceptionPacket : IMessage<DGBlockExceptionPacket>
    {
        private static readonly MessageParser<DGBlockExceptionPacket> _parser = new MessageParser<DGBlockExceptionPacket>(() => new DGBlockExceptionPacket());
        
        public static MessageParser<DGBlockExceptionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGBlockExceptionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint cmd_;
        public uint Cmd
        {
            get { return cmd_; }
            set { cmd_ = value; }
        }

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        public DGBlockExceptionPacket Clone() { return new DGBlockExceptionPacket(this); }

        public DGBlockExceptionPacket(DGBlockExceptionPacket other) : this()
        {
            cmd_ = other.cmd_;
            login_ = other.login_;
        }

        public override bool Equals(object other) { return Equals(other as DGBlockExceptionPacket); }
        
        public bool Equals(DGBlockExceptionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGBlockExceptionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
