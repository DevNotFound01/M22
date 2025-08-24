// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGDungeonSetFlagPacket : IMessage<GGDungeonSetFlagPacket>
    {
        private static readonly MessageParser<GGDungeonSetFlagPacket> _parser = new MessageParser<GGDungeonSetFlagPacket>(() => new GGDungeonSetFlagPacket());
        
        public static MessageParser<GGDungeonSetFlagPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGDungeonSetFlagPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private Google.Protobuf.ByteString flag_name_;
        public Google.Protobuf.ByteString FlagName
        {
            get { return flag_name_; }
            set { flag_name_ = value; }
        }

        private int flag_value_;
        public int FlagValue
        {
            get { return flag_value_; }
            set { flag_value_ = value; }
        }

        public GGDungeonSetFlagPacket Clone() { return new GGDungeonSetFlagPacket(this); }

        public GGDungeonSetFlagPacket(GGDungeonSetFlagPacket other) : this()
        {
            pid_ = other.pid_;
            flag_name_ = other.flag_name_;
            flag_value_ = other.flag_value_;
        }

        public override bool Equals(object other) { return Equals(other as GGDungeonSetFlagPacket); }
        
        public bool Equals(GGDungeonSetFlagPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGDungeonSetFlagPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
