// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGWhisperPlayerExistResultPacket : IMessage<DGWhisperPlayerExistResultPacket>
    {
        private static readonly MessageParser<DGWhisperPlayerExistResultPacket> _parser = new MessageParser<DGWhisperPlayerExistResultPacket>(() => new DGWhisperPlayerExistResultPacket());
        
        public static MessageParser<DGWhisperPlayerExistResultPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGWhisperPlayerExistResultPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        private Google.Protobuf.ByteString target_name_;
        public Google.Protobuf.ByteString TargetName
        {
            get { return target_name_; }
            set { target_name_ = value; }
        }

        private bool is_exist_;
        public bool IsExist
        {
            get { return is_exist_; }
            set { is_exist_ = value; }
        }

        private bool is_blocked_;
        public bool IsBlocked
        {
            get { return is_blocked_; }
            set { is_blocked_ = value; }
        }

        private bool return_money_;
        public bool ReturnMoney
        {
            get { return return_money_; }
            set { return_money_ = value; }
        }

        public DGWhisperPlayerExistResultPacket Clone() { return new DGWhisperPlayerExistResultPacket(this); }

        public DGWhisperPlayerExistResultPacket(DGWhisperPlayerExistResultPacket other) : this()
        {
            pid_ = other.pid_;
            message_ = other.message_;
            target_name_ = other.target_name_;
            is_exist_ = other.is_exist_;
            is_blocked_ = other.is_blocked_;
            return_money_ = other.return_money_;
        }

        public override bool Equals(object other) { return Equals(other as DGWhisperPlayerExistResultPacket); }
        
        public bool Equals(DGWhisperPlayerExistResultPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGWhisperPlayerExistResultPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
