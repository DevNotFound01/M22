// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDBlockExceptionPacket : IMessage<GDBlockExceptionPacket>
    {
        private static readonly MessageParser<GDBlockExceptionPacket> _parser = new MessageParser<GDBlockExceptionPacket>(() => new GDBlockExceptionPacket());
        
        public static MessageParser<GDBlockExceptionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDBlockExceptionPacket() { OnConstruction(); }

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

        public GDBlockExceptionPacket Clone() { return new GDBlockExceptionPacket(this); }

        public GDBlockExceptionPacket(GDBlockExceptionPacket other) : this()
        {
            cmd_ = other.cmd_;
            login_ = other.login_;
        }

        public override bool Equals(object other) { return Equals(other as GDBlockExceptionPacket); }
        
        public bool Equals(GDBlockExceptionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDBlockExceptionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
